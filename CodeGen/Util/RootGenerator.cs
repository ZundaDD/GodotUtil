using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;
using Microsoft.CodeAnalysis.CSharp;

namespace GodotUtil.CodeGen;

public readonly struct ClassContext
{
    public ClassDeclarationSyntax ClassDeclaration { get; }
    public INamedTypeSymbol ClassSymbol { get; }

    public ClassContext(ClassDeclarationSyntax classDeclaration, INamedTypeSymbol classSymbol)
    {
        ClassDeclaration = classDeclaration;
        ClassSymbol = classSymbol;
    }
}

[Generator]
public class RootGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var classDeclarations = context.SyntaxProvider.ForAttributeWithMetadataName(
            fullyQualifiedMetadataName: "GodotUtil.Attr.CodeGenAttribute",

            predicate: static (syntaxNode, cancellationToken) =>
            {
                return syntaxNode is ClassDeclarationSyntax classDecl &&
                       classDecl.Modifiers.Any(SyntaxKind.PartialKeyword);
            },

            transform: static (generatorAttributeSyntaxContext, cancellationToken) =>
            {
                var classDeclaration = (ClassDeclarationSyntax)generatorAttributeSyntaxContext.TargetNode;
                var classSymbol = (INamedTypeSymbol)generatorAttributeSyntaxContext.TargetSymbol;

                return new ClassContext(classDeclaration, classSymbol);
            });

        context.RegisterSourceOutput(classDeclarations, static (sourceProductionContext, item) =>
        {
            var source = GenerateSourceCode(item.ClassDeclaration, item.ClassSymbol);
            sourceProductionContext.AddSource($"{item.ClassSymbol.Name}.g.cs", SourceText.From(source, Encoding.UTF8));
        });
    }

    private static string GenerateSourceCode(ClassDeclarationSyntax cds, INamedTypeSymbol nts)
    {
        StringBuilder sb = new();

        sb.Append($@"
{cds.UsingPrefab()}
{cds.ClassHeaderPrefab(nts)}");

        new QuickRefPropertyCodeGen().GenCode(sb, cds, nts);
        new ObservablePropertyCodeGen().GenCode(sb, cds, nts);

        sb.Append("\n}");
        return sb.ToString();
    }
}