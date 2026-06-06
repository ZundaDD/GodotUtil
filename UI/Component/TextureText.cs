using Godot.Collections;
using Godot;
using Godotool;

namespace GodotUtil.UI.Component;

[GlobalClass]
public partial class TextureText : HBoxContainer
{
    [Export] private Dictionary<int, Texture2D> function;

    public void Set(string text)
    {
        int currentChildCount = GetChildCount();
        int requiredCount = text.Length;

        for (int i = currentChildCount - 1; i >= requiredCount; i--) GetChild(i).QueueFree();

        for (int i = 0; i < requiredCount; i++)
        {
            if (i < GetChildCount())
            {
                if (!function.ContainsKey(text[i])) Log.I(text[i]);
                GetChild<TextureRect>(i).Texture = function[text[i]];
            }
            else NewNumber(text[i]);
        }
    }

    private void NewNumber(char idx)
    {
        var obj = new TextureRect();
        AddChild(obj);

        obj.Texture = function[idx];
        obj.ExpandMode = TextureRect.ExpandModeEnum.FitWidthProportional;
        obj.Size = new Vector2(0, this.Size.Y);
    }
}