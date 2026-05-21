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

public abstract class AbstractGenerator : IIncrementalGenerator
{
    protected virtual string IDAttrName => "GodotUtil.Attr.CodeGenAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var classDeclarations = context.SyntaxProvider.ForAttributeWithMetadataName(
            fullyQualifiedMetadataName: IDAttrName,

            predicate: static (syntaxNode, cancellationToken) =>
                syntaxNode is ClassDeclarationSyntax classDecl
                && classDecl.Modifiers.Any(SyntaxKind.PartialKeyword),

            transform: static (generatorAttributeSyntaxContext, cancellationToken) =>
            {
                var classDeclaration = (ClassDeclarationSyntax)generatorAttributeSyntaxContext.TargetNode;
                var classSymbol = (INamedTypeSymbol)generatorAttributeSyntaxContext.TargetSymbol;

                return new ClassContext(classDeclaration, classSymbol);
            });

        context.RegisterSourceOutput(classDeclarations, (sourceProductionContext, item) =>
        {
            var source = Generate(item.ClassDeclaration, item.ClassSymbol);
            sourceProductionContext.AddSource($"{item.ClassSymbol.Name}.{GetType().Name}.g.cs", SourceText.From(source, Encoding.UTF8));
        });
    }

    protected abstract void GenCode(StringBuilder sb, ClassDeclarationSyntax cds, INamedTypeSymbol nts);

    public string Generate(ClassDeclarationSyntax cds, INamedTypeSymbol nts)
    {
        StringBuilder sb = new();

        sb.Append($@"
{cds.UsingPrefab()}
{cds.ClassHeaderPrefab(nts)}");

        GenCode(sb, cds, nts);

        sb.Append("\n}");
        return sb.ToString();
    }
}