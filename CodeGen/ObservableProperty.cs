using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace GodotUtil.CodeGen;

public class ObservablePropertyCodeGen : CodeGenComponent
{

    public override void GenCode(StringBuilder sb, ClassDeclarationSyntax classDeclaration, INamedTypeSymbol classSymbol)
    {
        foreach (var field in classDeclaration.ChildNodes()
                                              .OfType<FieldDeclarationSyntax>()
                                              .Where(n => n.HasAttribute("ObservableProperty")))
        {
            var fieldType = field.Declaration.Type;
            var fieldName = field.Declaration.Variables.First().Identifier.Text;
            var fieldNameNew = char.ToUpper(fieldName[0]) + fieldName.Substring(1);

            var validate = field.GetAttribute("ObservableProperty").GetUnique<LiteralExpressionSyntax>()?.Token.ValueText ?? string.Empty;

            sb.Append($@"
    /// <summary>On{fieldNameNew}Changed({fieldType} oldValue, {fieldType} newValue)</summary>
    public Action<{fieldType}, {fieldType}> On{fieldNameNew}Changed;
    public {fieldType} {fieldNameNew}
    {{
        get => {fieldName};
        set 
        {{");

            if (!string.IsNullOrEmpty(validate)) sb.Append($@"
            if (!{validate}(value)) return;");

            sb.Append($@"
            if ({fieldName} == value) return;
            var temp = {fieldName};
            {fieldName} = value;
            On{fieldNameNew}Changed?.Invoke(temp, value);
        }}
    }}
                    ");
        }
    }
}
