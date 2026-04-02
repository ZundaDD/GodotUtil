using Godot;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class ExpandEffect : UIEffect
{
    private Tween tween;

    [Export] private float expandScale;

    public override void Sample(Control control)
    {
        throw new System.NotImplementedException();
    }

    public override void Play(Tween parallel, Control control)
    {
        if (IsLoop)
        {
            tween = CreateTween();
        }
    }

    public override void Kill(Tween parallel, Control control)
    {
        throw new System.NotImplementedException();
    }
}