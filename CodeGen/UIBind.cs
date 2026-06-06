using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotUtil.CodeGen;

public readonly struct NameOfExpr(string root, string path, string raw)
{
    public string Root { get; } = root;

    public string Path { get; } = path;

    public string Raw { get; } = raw;

    public static NameOfExpr Make(string raw)
    {
        var tokens = raw.Split('.');
        string root = tokens.Length > 1 ? tokens[0].Trim() : "";
        string path = tokens.Length > 1 ? raw.Substring(root.Length + 1) : raw;

        return new NameOfExpr(root, path, raw);
    }
}

[Generator]
public class UIBindCodeGen : AbstractGenerator
{
    protected override string IDAttrName => "GodotUtil.Attr.AutoUIAttribute";

    protected override void GenCode(StringBuilder sb, ClassDeclarationSyntax cd, INamedTypeSymbol cs)
    {
        var className = cd.Identifier.Text;

        List<(NameOfExpr lexpr, NameOfExpr rexpr)> rawBind = new();
        List<(NameOfExpr func, List<NameOfExpr> paras)> rawInit = new();
        HashSet<string> localMemberNames = new();

        //采用O(N)的扫描，虽然看上去有点丑，比LINQ好一点点
        foreach (var member in cd.Members)
        {
            if (member is PropertyDeclarationSyntax pds)
                localMemberNames.Add(pds.Identifier.ValueText);
            else if (member is FieldDeclarationSyntax fds)
                localMemberNames.Add(fds.Declaration.Variables[0].Identifier.ValueText);

            if (member.AttributeLists.Count == 0) continue;

            foreach (var attrList in member.AttributeLists)
            {
                foreach (var attr in attrList.Attributes)
                {
                    string attrName = attr.Name.ToString();

                    switch (member, attrName)
                    {
                        case (MethodDeclarationSyntax mds, "MethodBind"):
                            rawBind.Add((
                                NameOfExpr.Make(attr.GetAt(0).UnPatchNameof()),
                                NameOfExpr.Make($"this.{mds.Identifier.ValueText}")
                            ));
                            break;

                        case (FieldDeclarationSyntax or PropertyDeclarationSyntax, "ComponentBind"):
                            rawBind.Add((
                                NameOfExpr.Make(attr.GetAt(0).UnPatchNameof()),
                                NameOfExpr.Make(attr.GetAt(1).UnPatchNameof())
                            ));
                            break;

                        case (FieldDeclarationSyntax or PropertyDeclarationSyntax, "ComponentAdapt"):
                            rawBind.Add((
                                NameOfExpr.Make(attr.GetAt(0).UnPatchNameof()),
                                NameOfExpr.Make(GenAdaptCode(sb, attr.GetAt(2).UnPatchEnumPrefix(),
                                 attr.GetAt(1).UnPatchNameof()))
                            ));
                            break;

                        case (FieldDeclarationSyntax or PropertyDeclarationSyntax, "ComponentInit"):
                            rawInit.Add((
                                NameOfExpr.Make(attr.GetAt(0).UnPatchNameof()),
                                ParseInitParas(attr, 1)
                            ));
                            break;
                    }
                }
            }
        }

        var lroot = rawBind.Where(b => !string.IsNullOrEmpty(b.lexpr.Root) && b.lexpr.Root != className).Select(b => b.lexpr.Root);
        var rroot = rawBind.Where(b => !string.IsNullOrEmpty(b.rexpr.Root) && b.rexpr.Root != className).Select(b => b.rexpr.Root);
        var initRoot = rawInit.SelectMany(b => b.paras.Where(n => !string.IsNullOrEmpty(n.Root) && n.Root != className).Select(n => n.Root));

        List<string> ctxList = lroot.Concat(rroot).Concat(initRoot).Distinct().Except(localMemberNames).Except(["this"]).ToList();

        List<(string left, string right)> finalBind = new();

        foreach (var bind in rawBind)
        {
            var lexpr = bind.lexpr;
            var rexpr = bind.rexpr;

            //默认直接使用
            string lValue = bind.lexpr.Raw;
            string rValue = bind.rexpr.Raw;

            //如果指明是类本身
            if (lexpr.Root == className) lValue = $"this.{bind.lexpr.Path}";
            else
            {
                //排查是否是需要外部注入的类
                int ctxIndex = ctxList.IndexOf(lexpr.Root);
                if (ctxIndex != -1) lValue = $"__ctx{lexpr.Root}.{lexpr.Path}";
                //如果不是，表明是对类成员的引用
            }

            if (rexpr.Root == className) rValue = $"this.{bind.rexpr.Path}";
            else
            {
                //排查是否是需要外部注入的类
                int ctxIndex = ctxList.IndexOf(rexpr.Root);
                if (ctxIndex != -1) rValue = $"__ctx{rexpr.Root}.{rexpr.Path}";
                //如果不是，表明是对类成员的引用
            }

            finalBind.Add((lValue, rValue));
        }

        //下面开始纯生成代码
        StringBuilder para = new();
        StringBuilder bindCtx = new();
        StringBuilder bindEvent = new();
        StringBuilder unbindEvent = new();
        StringBuilder initEvent = new();

        foreach (var init in rawInit)
        {
            initEvent.Append($@"
        {init.func.Raw}(");

            for (int i = 0; i < init.paras.Count; i++)
            {
                var p = init.paras[i];

                int ctxIndex = ctxList.IndexOf(p.Root);
                if (ctxIndex != -1) initEvent.Append($"__ctx{p.Root}.{p.Path}");
                else initEvent.Append($"{p.Raw}");

                if (i < init.paras.Count - 1) initEvent.Append(", ");
            }

            initEvent.Append(");\n");
        }


        for (int i = 0; i < ctxList.Count; i++)
        {
            string s = ctxList[i];

            if (i != 0) para.Append(", ");
            para.Append($"{s} ctx{s}");

            bindCtx.Append($@"
        __ctx{s} = ctx{s};
        ");

            sb.Append($@"
    protected {s} __ctx{s};
    ");
        }

        foreach (var (l, r) in finalBind)
        {
            bindEvent.Append($@"
        {l} += {r};
        ");
            unbindEvent.Append($@"
        {l} -= {r};
        ");
        }

        sb.Append($@"
    private bool __binded = false;
    public void Bind({para})
    {{
        {bindCtx}
        
        if(__binded) UnBind();
        __binded = true;

        {bindEvent}

        {initEvent}
    }}

    public void UnBind()
    {{
        GD.Print($""{{Name}} Unbind"");
        __binded = false;
        {unbindEvent}
    }}
    ");

    }

    private List<NameOfExpr> ParseInitParas(AttributeSyntax ats, int startIdx)
    {
        if (ats.ArgumentList == null) return [];
        if (startIdx >= ats.ArgumentList.Arguments.Count) return [];

        return ats.ArgumentList.Arguments.Skip(startIdx)
        .Select(x => NameOfExpr.Make(x.Expression?.ToString().UnPatchNameof()))
        .ToList();
    }

    private string GenAdaptCode(StringBuilder sb, string adaptType, string rawMethod)
    {
        string safeTarget = rawMethod.Replace(".", "_");

        string adapterName = $"__Adapt_{adaptType}_{safeTarget}";

        switch (adaptType)
        {
            case "NewIntValue":
                sb.Append(@$"
    private void {adapterName}(int arg0, int arg1) => this.{rawMethod}(arg1);");
                break;

            case "NewLongValue":
                sb.Append(@$"
    private void {adapterName}(long arg0, long arg1) => this.{rawMethod}(arg1);");
                break;

            case "NewFloatValue":
                sb.Append(@$"
    private void {adapterName}(float arg0, float arg1) => this.{rawMethod}(arg1);");
                break;

            case "NewIntAssign":
                sb.Append(@$"
    private void {adapterName}(int arg0, int arg1) => this.{rawMethod} = arg1;");
                break;

            case "NewFloatAssign":
                sb.Append(@$"
    private void {adapterName}(float arg0, float arg1) => this.{rawMethod} = arg1;");
                break;

            case "SetBoolTrue":
                sb.Append(@$"
    private void {adapterName}() => this.{rawMethod}(true);");
                break;

            case "SetBoolFalse":
                sb.Append(@$"
    private void {adapterName}() => this.{rawMethod}(false);");
                break;

            default:
                //sb.Append($"\n        this.{rawMethod}(arg0, arg1);");
                break;
        }

        return $"this.{adapterName}";
    }
}