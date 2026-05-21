using Godot;
using GodotUtil.Util;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class PluckEffect : UIEffect
{
    private Tween tween;

    private Vector2 originPos;

    [Export] public Vector2 PluckDelta { get; private set; }

    public override void Sample(CanvasItem control)
        => originPos = control.GetPos();


    public override bool Play(Tween parallel, CanvasItem control)
    {
        if (IsLoop)
        {
            tween = CreateTween().SetLoops();
            tween.TweenProperty(control, "position", originPos + PluckDelta, TweenTime);
            tween.TweenProperty(control, "position", originPos, TweenTime);
        }
        else
        {
            parallel.TweenProperty(control, "position", originPos + PluckDelta, TweenTime);
        }

        return !IsLoop;
    }

    public override void KillInst(CanvasItem control)
        => control.SetPos(originPos);

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        tween?.Kill();
        tween = null;

        parallel.TweenProperty(control, "position", originPos, TweenTime)
                .SetTrans(TransitionT.Sine)
                .SetEase(EaseT.Out);

        return true;
    }
}