namespace GodotUtil.Numeric;

/// <summary>
/// 修饰种类
/// </summary>
public enum ModifyType
{
    /// <summary>
    /// 加算
    /// </summary>
    Add,

    /// <summary>
    /// 乘算
    /// </summary>
    Multiply
}

/// <summary>
/// 数值修饰
/// </summary>
public class ValueMod
{
    public float Value { get; set; }
    public ModifyType Type { get; set; }
    public string Group { get; set; }
    public string Source { get; set; }

    public ValueMod(float value, ModifyType type, string group = null, string source = null)
    {
        Value = value;
        Type = type;
        Group = group ?? "Default";
        Source = source ?? "None";
    }

    public override string ToString()
    {
        char addOrMinus = Value > 0 ? '+' : '-';
        float percentOrOrig = Type == ModifyType.Multiply ? Value * 100 : Value;
        char percentOrNone = Type == ModifyType.Multiply ? '%' : ' ';
        return $"{Group} : {addOrMinus}{percentOrOrig:0.00}{percentOrNone} [{Source}]";
    }
}