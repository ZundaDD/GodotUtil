using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace GodotUtil.CodeGen;

[Generator]
public class ObservablePropertyCodeGen : AbstractGenerator
{
    protected override void GenCode(StringBuilder sb, ClassDeclarationSyntax cds, INamedTypeSymbol nts)
    {
        foreach (var (field, attr) in cds.GetChildWith<FieldDeclarationSyntax>("ObservableProperty"))
        {
            var fieldType = field.Declaration.Type;
            var fieldName = field.Declaration.Variables.First().Identifier.Text;
            var fieldNameNew = char.ToUpper(fieldName[0]) + fieldName.Substring(1);

            var validate = attr.GetUnique<LiteralExpressionSyntax>()?.Token.ValueText ?? string.Empty;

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

        foreach (var (field, attr) in cds.GetChildWith<FieldDeclarationSyntax>("ObservableClampProperty"))
        {
            var fieldType = field.Declaration.Type;
            var fieldName = field.Declaration.Variables.First().Identifier.Text;
            var fieldNameNew = char.ToUpper(fieldName[0]) + fieldName.Substring(1);

            var minimum = attr.GetAt(0).Trim('\"');
            var maximum = attr.GetAt(1).Trim('\"');

            sb.Append($@"
    /// <summary>On{fieldNameNew}Changed({fieldType} oldValue, {fieldType} newValue)</summary>
    public Action<{fieldType}, {fieldType}> On{fieldNameNew}Changed;
    public {fieldType} {fieldNameNew}
    {{
        get => {fieldName};
        set 
        {{");
            if (!string.IsNullOrEmpty(maximum) && !string.IsNullOrEmpty(minimum)) sb.Append($@"
            value = Math.Clamp(value, {minimum}, {maximum});");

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
