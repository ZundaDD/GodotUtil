using Godot;
using GodotUtil.Util;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class RotateEffect : UIEffect
{
    private Tween tween;
    private float originAngle;

    [Export] public Vector2 RotateAngles { get; private set; }

    public override void Sample(CanvasItem control)
        => originAngle = control.GetRot();

    public override bool Play(Tween parallel, CanvasItem control)
    {
        tween = CreateTween().SetLoops();
        tween.SetTrans(TransitionT.Sine);
        tween.TweenProperty(control, "rotation_degrees", originAngle + RotateAngles.Y, TweenTime);
        tween.TweenProperty(control, "rotation_degrees", originAngle + RotateAngles.X, TweenTime);

        return false;
    }

    public override void KillInst(CanvasItem control)
        => control.SetRot(originAngle);

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        tween?.Kill();
        tween = null;

        parallel.TweenProperty(control, "rotation_degrees", originAngle, TweenTime);
        return true;
    }
}