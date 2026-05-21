using Godot;

namespace GodotUtil.UI.Effect;

[GlobalClass]
public partial class GlowEffect : UIEffect
{
    private ShaderMaterial glowMaterial;

    [Export] public Control Target { get; private set; }

    [Export] public float GlowIntensity { get; private set; }

    public override void Sample(CanvasItem control)
    {
        if (Target.Material is ShaderMaterial sourceMat)
        {
            glowMaterial = sourceMat.Duplicate() as ShaderMaterial;
            Target.Material = glowMaterial;
            glowMaterial.SetShaderParameter("base_intensity", 0f);
        }
    }

    public override bool Play(Tween parallel, CanvasItem control)
    {
        parallel.TweenMethod(
                Callable.From<float>(v => glowMaterial.SetShaderParameter("base_intensity", v)), 0f, GlowIntensity, TweenTime);
        return true;
    }

    public override void KillInst(CanvasItem control)
    {
        glowMaterial.SetShaderParameter("base_intensity", 0f);
    }

    public override bool Kill(Tween parallel, CanvasItem control)
    {
        parallel.TweenMethod(
               Callable.From<float>(v => glowMaterial.SetShaderParameter("base_intensity", v)), GlowIntensity, 0f, TweenTime);
        return true;
    }
}