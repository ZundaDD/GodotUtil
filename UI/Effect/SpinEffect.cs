using Godot;
using GodotUtil.Util;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class SpinEffect : UIEffect
{
    private Tween tween;
    private float originAngle;

    [Export] public float SpinDegrees { get; private set; } = 360f;

    public override void Sample(CanvasItem control)
         => originAngle = control.GetRot();

    public override bool Play(Tween parallel, CanvasItem control)
    {
        tween = CreateTween().SetLoops();
        tween.SetTrans(TransitionT.Linear);
        tween.TweenProperty(control, "rotation_degrees", SpinDegrees, TweenTime).AsRelative();

        return false;
    }

    public override void KillInst(CanvasItem control)
        => control.SetRot(originAngle);

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        tween?.Kill();
        tween = null;

        parallel.TweenProperty(control, "rotation_degrees", originAngle, TweenTime)
                .SetTrans(TransitionT.Sine)
                .SetEase(EaseT.Out);

        return true;
    }
}