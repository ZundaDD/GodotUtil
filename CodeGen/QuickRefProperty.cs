using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace GodotUtil.CodeGen;

[Generator]
public class QuickRefPropertyCodeGen : AbstractGenerator
{
    protected override void GenCode(StringBuilder sb, ClassDeclarationSyntax cds, INamedTypeSymbol nts)
    {
        foreach (var (property, attr) in cds.GetChildWith<PropertyDeclarationSyntax>("QuickRef"))
        {
            var propertyType = property.Type;
            var propertyName = property.Identifier.Text;

            var staticText = property.IsStaticProperty() ? "static " : string.Empty;
            var quickRefName = attr.GetUnique<LiteralExpressionSyntax>()?.Token.ValueText ?? string.Empty;

            sb.Append($@"
    public {staticText}{propertyType} {quickRefName} => {propertyName};");
        }
    }
}