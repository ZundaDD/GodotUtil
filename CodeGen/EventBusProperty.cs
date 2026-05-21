using Microsoft.CodeAnalysis;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace GodotUtil.CodeGen;

[Generator]
public class EventBusCodeGen : AbstractGenerator
{
    protected override string IDAttrName => "GodotUtil.Attr.EventBusAttribute";

    protected override void GenCode(StringBuilder sb, ClassDeclarationSyntax cds, INamedTypeSymbol nts)
    {
        foreach (var (field, attr) in cds.GetChildWith<FieldDeclarationSyntax>("ObservableProperty"))
        {
            var fieldType = field.Declaration.Type;
            var fieldName = field.Declaration.Variables.First().Identifier.Text;
            var fieldNameNew = char.ToUpper(fieldName[0]) + fieldName.Substring(1);

            var validate = attr.GetUnique<LiteralExpressionSyntax>()?.Token.ValueText ?? string.Empty;

            sb.Append(@"
    /// <summary>
    /// 异步同步委托：Action<{enumName}, Payload>
    /// </summary>
    public static Action<{enumName}, object> Async;
    ");

            foreach (var member in nts.GetMembers().OfType<IFieldSymbol>())
            {
                var eventAttr = member.GetAttributes().FirstOrDefault(a => a.AttributeClass?.Name == "EventAttribute");

                if (eventAttr == null) continue;

                string methodName = $"Send{member.Name}";
                string enumValue = $"{nts.Name}.{member.Name}";

                string payloadType = null;
                if (eventAttr.ConstructorArguments.Length > 0 && eventAttr.ConstructorArguments[0].Value is string typeName)
                {
                    payloadType = typeName;
                }

                if (string.IsNullOrEmpty(payloadType))
                {
                    // 无参：SendAeEnd()
                    sb.AppendLine($"    public static void {methodName}() => Async?.Invoke({enumValue}, null);");
                }
                else
                {
                    // 有参：SendUnitActStart(ActWithAssignCommand data)
                    //sb.AppendLine($"    public static void {methodName}({payloadType} data) => Async?.Invoke({enumValue}, data);");
                }
            }
        }
    }
}
