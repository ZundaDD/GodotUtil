using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Linq;

namespace GodotUtil.CodeGen;

internal static class SymbolExtensions
{
    internal static bool Implements(this INamedTypeSymbol symbol, string name) => symbol.AllInterfaces.Any(i => i.Name == name);

    internal static bool InheritsFrom(this INamedTypeSymbol symbol, string name)
    {
        if (symbol != null) symbol = symbol.BaseType;
        while (symbol != null)
        {
            if (symbol.Name == name) return true;
            symbol = symbol.BaseType;
        }
        return false;
    }

    internal static bool IsStaticProperty(this PropertyDeclarationSyntax node)
        => node.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword));

    internal static bool DirectlyInheritsFrom(this ClassDeclarationSyntax node, string name)
        => node.BaseList != null && node.BaseList.Types.Any(t => t.ToString() == name);

    internal static bool IsPartialClass(this ClassDeclarationSyntax node)
        => node.Modifiers.Any(m => m.IsKind(SyntaxKind.PartialKeyword));

    internal static IEnumerable<string> GetUsingsInFile(this ClassDeclarationSyntax node)
        => node.SyntaxTree.GetRoot().DescendantNodes().OfType<UsingDirectiveSyntax>().Select(u => u.Name.ToString());

    internal static string GetNamespace(this SyntaxNode node)
    {
        var current = node;
        while (current is not NamespaceDeclarationSyntax)
        {
            current = current.Parent;
            if (current == null) return string.Empty;
        }
        return (current as NamespaceDeclarationSyntax).Name.ToString();
    }

    internal static (string typed, string notype) GetParameters(this IMethodSymbol method)
    {
        var parameterSymbols = method.Parameters;

        var parameterStrings = parameterSymbols.Select(p =>
        {
            string typeName = p.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            string paramName = p.Name;

            return ($"{typeName} {paramName}", paramName);
        });

        string fullParameterList = string.Join(", ", parameterStrings.Select(p => p.Item1));
        string parameterWithoutType = string.Join(", ", parameterStrings.Select(p => p.Item2));
        return (fullParameterList, parameterWithoutType);
    }


    internal static bool HasAttribute(this MemberDeclarationSyntax node, string name)
        => node.AttributeLists.Any(al => al.Attributes.Any(a => a.Name.ToString() == name));

    internal static AttributeSyntax GetAttribute(this MemberDeclarationSyntax node, string name)
    {
        foreach (var al in node.AttributeLists)
            foreach (var a in al.Attributes)
                if (a.Name.ToString() == name) return a;
        return null;
    }

    internal static IEnumerable<(T, AttributeSyntax)> GetChildWith<T>
    (this ClassDeclarationSyntax cd, string attributeName) where T : MemberDeclarationSyntax
    {
        string nameWithSuffix = attributeName + "Attribute";

        foreach (var member in cd.Members.OfType<T>())
        {
            foreach (var al in member.AttributeLists)
            {
                foreach (var attr in al.Attributes)
                {
                    var attrName = attr.Name.ToString();
                    if (attrName == attributeName || attrName == nameWithSuffix) yield return (member, attr);

                }
            }
        }
    }



    internal static T GetUnique<T>(this AttributeSyntax node) where T : ExpressionSyntax
        => node.ArgumentList?.Arguments.Select(a => a.Expression).OfType<T>().FirstOrDefault();

    internal static string GetValue(this AttributeSyntax node, string property)
    {
        var element = node.ArgumentList?.Arguments.Where(a => a.NameColon != null && a.NameColon.Name.Identifier.ValueText == property).FirstOrDefault();
        return element?.Expression?.ToString();
    }

    internal static string GetAt(this AttributeSyntax node, int index)
    {
        if (node.ArgumentList == null) return null;
        if (index < 0 || index >= node.ArgumentList.Arguments.Count) return null;

        return node.ArgumentList.Arguments[index].Expression?.ToString();
    }

    internal static string UnPatchEnumPrefix(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        input = input.Trim();

        var token = input.Split('.');
        if (token.Length == 1) return input;
        else return token[1];
    }

    internal static string UnPatchNameof(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        input = input.Trim();

        if (input.StartsWith("nameof") && input.Contains('(') && input.EndsWith(")"))
        {
            int startIndex = input.IndexOf('(') + 1;
            int length = input.Length - startIndex - 1;

            if (length > 0) input = input.Substring(startIndex, length);
        }

        input = input.Replace(" ", "").Replace("\n", "").Replace("\r", "").Replace("\t", "");

        return input;
    }

    internal static string GetClass(this FieldDeclarationSyntax node)
        => (node.Parent as ClassDeclarationSyntax).Identifier.Text;

    internal static string GetFullName(this INamedTypeSymbol symbol)
    {
        var name = symbol.Name;
        while (symbol.ContainingType != null) name = (symbol = symbol.ContainingType).Name + "." + name;
        return name;
    }
}