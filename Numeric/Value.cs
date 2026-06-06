using System;
using System.Collections.Generic;
using System.Text;
using GodotUtil.Attr;

namespace GodotUtil.Numeric;

/// <summary>
/// 可修饰的数值
/// </summary>
/// <param name="name">数值名</param>
/// <param name="min">最小值</param>
/// <param name="max">最大值</param>
[CodeGen]
public partial class Value(string name, float init = 0f, float min = 0f, float max = float.MaxValue)
{
    public string Name { get; set; } = name;

    public float Base { get; set; } = init;

    public float Min { get; set; } = min;

    public float Max { get; set; } = max;

    [ObservableClampProperty("Min", "Max")] public float v = init;

    public Action<int, int> OnIntChanged;

    public Action OnModified;

    public int VInt => (int)V;

    public List<ValueMod> Modify { get; init; } = new();

    public void InitAdd(float value, string source = null) => Init(Base + value, source);

    public void Init(float value, string source = null)
    {
        //TraceLog.Set(Name, source, Base, value);
        Base = value;
        V = value;
    }

    public void AddModify(ValueMod modify)
    {
        Modify.Add(modify);
        OnModified?.Invoke();
        UpdateV();
    }

    public virtual void UpdateV()
    {
        var orig = V;
        float acc = Base;
        Dictionary<string, float> multiply = new();

        foreach (var m in Modify)
        {
            switch (m.Type)
            {
                case ModifyType.Add:
                    acc += m.Value;
                    break;
                case ModifyType.Multiply:
                    if (!multiply.ContainsKey(m.Group)) multiply[m.Group] = 1;
                    multiply[m.Group] += m.Value;
                    break;
            }
        }

        foreach (var m in multiply.Values) acc *= m;

        V = Math.Clamp(acc, Min, Max);
        if ((int)orig != (int)V) OnIntChanged?.Invoke((int)orig, (int)V);
    }

    public override string ToString()
    {
        float acc = 0;
        Dictionary<string, float> multiply = new();

        foreach (var m in Modify)
        {
            switch (m.Type)
            {
                case ModifyType.Add:
                    acc += m.Value;
                    break;
                case ModifyType.Multiply:
                    if (!multiply.ContainsKey(m.Group)) multiply[m.Group] = 1;
                    multiply[m.Group] += m.Value;
                    break;
            }
        }

        StringBuilder sb = new();
        sb.Append($"{Name.PadLeft(15)}[{Min}, {(Max == float.MaxValue ? "Inf" : Max)}]{Base:0.00} + {acc:0.00}");
        foreach (var v in multiply.Values) sb.Append($" * {v:0.00}");
        sb.Append($" = {V:0.00}");

        return sb.ToString();
    }
}
