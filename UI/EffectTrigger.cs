using System;
using System.Linq;
using Godot;
using Godot.Collections;
using GodotUtil.UI.Effect;

namespace GodotUtil.UI;

[GlobalClass]
public partial class EffectTrigger : Node
{
    [Export] private CanvasItem TweenControl { get; set; }

    [Export] private Array<UIEffect> IdleEffect { get; set; }

    [Export] private Array<UIEffect> OnHoverEffect { get; set; }

    [Export] private Array<UIEffect> ManualEffect { get; set; }

    public override void _Ready()
    {
        if (TweenControl is Control c)
        {
            c.PivotOffset = c.Size / 2;
            c.Resized += () => c.PivotOffset = c.Size / 2;

            if (OnHoverEffect != null && OnHoverEffect.Count > 0)
            {
                c.MouseEntered += HoverIn;
                c.MouseExited += HoverOut;
            }
        }

        Sample();

        if (IdleEffect != null && IdleEffect.Count > 0) Play(IdleEffect);
    }

    public override void _ExitTree()
    {
        if (TweenControl is Control c && TweenControl != null && OnHoverEffect != null && OnHoverEffect.Count > 0)
        {
            c.MouseEntered -= HoverIn;
            c.MouseExited -= HoverOut;
        }
    }

    public void Sample()
    {
        foreach (var child in GetChildren().OfType<UIEffect>()) child.Sample(TweenControl);
    }

    public void HoverIn() => Play(OnHoverEffect);
    public void HoverOut() => Kill(OnHoverEffect);

    public Action OnManualInFinished;
    public void ManualIn(bool parallel = true, bool inst = false)
    {
        var tween = Play(ManualEffect, parallel);
        if (tween != null && OnManualInFinished != null && !inst) tween.Finished += OnManualInFinished;
    }

    public Action OnManualOutFinished;
    public void ManualOut(bool parallel = true, bool inst = false)
    {
        var tween = Kill(ManualEffect, parallel, inst);
        if (tween != null && OnManualOutFinished != null && !inst) tween.Finished += OnManualOutFinished;
    }

    private Tween Play(Array<UIEffect> effects, bool parallel = true)
    {
        var tween = TweenControl.CreateTween().SetParallel(parallel);

        bool used = false;
        foreach (var effect in effects) used |= effect.Play(tween, TweenControl);
        if (!used) tween.Kill();

        return tween;
    }

    private Tween Kill(Array<UIEffect> effects, bool parallel = true, bool inst = false)
    {
        if (inst)
        {
            foreach (var effect in effects) effect.KillInst(TweenControl);
            return null;
        }

        var tween = TweenControl.CreateTween().SetParallel(parallel);

        bool used = false;
        foreach (var effect in effects) used |= effect.Kill(tween, TweenControl);
        if (!used) tween.Kill();

        return tween;
    }
}