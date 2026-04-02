using System.Linq;
using Godot;
using Godot.Collections;
using GodotUtil.UI.Effect;

namespace GodotUtil.UI;

[GlobalClass]
public partial class EffectTrigger : Node
{
    [Export] private Control TweenControl { get; set; }

    [Export] private Array<UIEffect> OnHoverEffect { get; set; }

    public override void _Ready()
    {
        if (TweenControl == null) TweenControl = GetParent<Control>();
        foreach (var c in GetChildren().OfType<UIEffect>()) c.Sample(TweenControl);

        TweenControl.MouseEntered += Play;
        TweenControl.MouseExited += Kill;
    }

    public void Play()
    {

    }

    public void Kill()
    {

    }
}