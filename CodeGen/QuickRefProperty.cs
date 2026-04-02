using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace GodotUtil.CodeGen;

public class QuickRefPropertyCodeGen : CodeGenComponent
{
    public override void GenCode(StringBuilder sb, ClassDeclarationSyntax classDeclaration, INamedTypeSymbol classSymbol)
    {
        foreach (var property in classDeclaration.ChildNodes()
                                                .OfType<PropertyDeclarationSyntax>()
                                                .Where(n => n.HasAttribute("QuickRef")))
        {
            var propertyType = property.Type;
            var propertyName = property.Identifier.Text;

            var staticText = property.IsStaticProperty() ? "static " : string.Empty;
            var quickRefName = property.GetAttribute("QuickRef").GetUnique<LiteralExpressionSyntax>()?.Token.ValueText ?? string.Empty;

            sb.Append($@"
    public {staticText}{propertyType} {quickRefName} => {propertyName};");
        }
    }
}