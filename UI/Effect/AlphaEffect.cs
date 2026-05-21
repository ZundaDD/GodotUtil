using Godot;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class AlphaEffect : UIEffect
{
    private Tween tween;
    private float originAlpha;

    [Export] private float targetAlpha = 0f;

    public override void Sample(CanvasItem control)
    {
        originAlpha = control.SelfModulate.A;
    }

    public override bool Play(Tween parallel, CanvasItem control)
    {
        if (IsLoop)
        {
            tween = CreateTween().SetLoops();
            tween.TweenProperty(control, "self_modulate:a", targetAlpha, TweenTime);
            tween.TweenProperty(control, "self_modulate:a", originAlpha, TweenTime);
        }
        else
        {
            parallel.TweenProperty(control, "self_modulate:a", targetAlpha, TweenTime);
        }

        return !IsLoop;
    }

    public override void KillInst(CanvasItem control)
    {
        control.SelfModulate = new Color(control.SelfModulate, originAlpha);
    }

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        tween?.Kill();
        tween = null;

        parallel.TweenProperty(control, "self_modulate:a", originAlpha, TweenTime);
        return true;
    }
}