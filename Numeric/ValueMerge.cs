using System;
using System.Collections.Generic;
using GodotUtil.Attr;

namespace GodotUtil.Numeric;

[CodeGen]
public partial class ValueMerge(string name, float init = 0f, float min = 0f, float max = float.MaxValue) : Value(name, init, min, max)
{
    public Value refValue { get; protected set; }

    public void Bind(Value value)
    {
        if (refValue != null)
        {
            refValue.OnModified -= UpdateV;
        }

        refValue = value;
        UpdateV();

        refValue.OnModified += UpdateV;
    }

    public override void UpdateV()
    {
        var orig = V;
        float acc = Base;
        Dictionary<string, float> multiply = new();

        if (refValue != null)
        {
            foreach (var m in refValue.Modify)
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
        }

        foreach (var m in this.Modify)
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
}