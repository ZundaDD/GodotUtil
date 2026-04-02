using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace GodotUtil.CodeGen;

public abstract class CodeGenComponent
{
    public abstract void GenCode(StringBuilder sb, ClassDeclarationSyntax classDeclaration, INamedTypeSymbol classSymbol);
}