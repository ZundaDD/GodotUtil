using Godot;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public abstract partial class UIEffect : Node
{
    [Export] public bool IsLoop { get; private set; }

    [Export] public float TweenTime { get; private set; }

    public abstract void Sample(Control control);

    public abstract void Play(Tween parallel, Control control);

    public abstract void Kill(Tween parallel, Control control);
}