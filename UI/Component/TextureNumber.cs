using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace GodotUtil.UI.Component;

[GlobalClass]
public partial class TextureNumber : HBoxContainer
{
    [Export] private Array<Texture2D> Numbers { get; set; }

    public void Set(int _, int number) => Set(number);

    public void Set(int number)
    {
        number = Math.Abs(number);
        List<int> digits = new();

        if (number == 0) digits.Add(0);
        else
        {
            while (number != 0)
            {
                digits.Add(number % 10);
                number /= 10;
            }
            digits.Reverse();
        }

        int currentChildCount = GetChildCount();
        int requiredCount = digits.Count;

        for (int i = currentChildCount - 1; i >= requiredCount; i--) GetChild(i).QueueFree();

        for (int i = 0; i < requiredCount; i++)
        {
            if (i < GetChildCount())
            {
                GetChild<TextureRect>(i).Texture = Numbers[Math.Clamp(digits[i], 0, Numbers.Count - 1)];
            }
            else NewNumber(digits[i], i);
        }
    }

    private void NewNumber(int digit, int index)
    {
        var obj = new TextureRect();
        AddChild(obj);

        obj.Texture = Numbers[Math.Clamp(digit, 0, Numbers.Count - 1)];
        obj.ExpandMode = TextureRect.ExpandModeEnum.FitWidthProportional;
        obj.Size = new Vector2(0, this.Size.Y);
    }
}