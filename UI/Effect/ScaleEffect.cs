using Godot;
using GodotUtil.Util;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class ScaleEffect : UIEffect
{
    private Tween tween;
    private Vector2 originScale;

    [Export] public Vector2 ScaleTo { get; private set; }

    public override void Sample(CanvasItem control)
        => originScale = control.GetScale();

    public override bool Play(Tween parallel, CanvasItem control)
    {
        if (IsLoop)
        {
            tween = CreateTween().SetLoops();
            tween.TweenProperty(control, "scale", originScale * ScaleTo, TweenTime);
            tween.TweenProperty(control, "scale", originScale, TweenTime);
        }
        else
        {
            parallel.TweenProperty(control, "scale", originScale * ScaleTo, TweenTime);
        }

        return !IsLoop;
    }

    public override void KillInst(CanvasItem control)
    => control.SetScale(originScale);

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        tween?.Kill();
        tween = null;

        parallel.TweenProperty(control, "scale", originScale, TweenTime);

        return true;
    }
}