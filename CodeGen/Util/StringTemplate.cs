using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotUtil.CodeGen;

internal static class StringPrefabs
{
    internal static string InstancePrefab(string className)
    {
        return $@"
    public static {className} Instance {{
        get
        {{
            if(instance == null)
            {{
                var root = (SceneTree)Engine.GetMainLoop();
                instance = root.Root.GetNode<{className}>(""{className}Instance"");
            }}
            return instance;
        }}
    }}

    private static {className} instance;
";
    }

    internal static string UsingPrefab(this ClassDeclarationSyntax classDeclaration)
    {
        StringBuilder sb = new();

        var usings = classDeclaration.GetUsingsInFile();
        foreach (var us in usings) sb.AppendLine($"using {us};");
        if (!usings.Contains("System")) sb.AppendLine("using System;");

        return sb.ToString();
    }

    internal static string ClassHeaderPrefab(this ClassDeclarationSyntax cd, INamedTypeSymbol nts)
    {
        var namesp = nts.ContainingNamespace?.ToString() ?? string.Empty; ;
        var namespText = namesp == string.Empty ? string.Empty : $"namespace {namesp};\n";
        return $@"
{namespText}     
public partial class {cd.Identifier.Text}{(nts.IsGenericType ? "<T>" : string.Empty)}
{{
        ";

    }
}
