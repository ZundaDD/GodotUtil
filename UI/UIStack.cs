using System.Collections.Generic;
using Godot;
using GodotUtil.Attr;
using GodotUtil.Time;

namespace GodotUtil.UI;

[GlobalClass]
[CodeGen]
public partial class UIStack : CanvasLayer
{
    [QuickRef("I")] public static UIStack Instance { get; private set; }

    [Export] private int ZIndexFactor { get; set; } = 10;

    private readonly Stack<(UIPanel c, int z)> stack = new();

    public override void _EnterTree() => Instance = this;

    /// <summary>
    /// 将指定panel设为目前最高层的UI
    /// </summary>
    /// <param name="panel"></param>
    public void Open(UIPanel panel, bool init = true)
    {
        if (stack.Count > 0)
        {
            (UIPanel previousTop, int z) = stack.Peek();
            previousTop.ProcessMode = ProcessModeEnum.Disabled;
        }
        else
        {
            Clock.I.Pause();
        }

        stack.Push((panel, panel.ZIndex));
        panel.ZIndex += stack.Count * ZIndexFactor;

        if (panel.GetParent() != this) AddChild(panel);

        panel.Show();
        panel.MoveToFront();
        if (init) panel.OnOpen();
    }

    public void Close(bool free = true)
    {
        if (stack.Count == 0) return;

        (UIPanel topPanel, int z) = stack.Pop();
        topPanel.ZIndex = z;

        topPanel.OnClose();

        if (free) topPanel.QueueFree();
        else topPanel.Hide();

        if (stack.Count > 0)
        {
            (UIPanel newTop, int _) = stack.Peek();
            newTop.ProcessMode = ProcessModeEnum.Always;
        }
        else
        {
            Clock.I.UnPause();
        }
    }
}