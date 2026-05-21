using Godot;

namespace GodotUtil.UI.Component;

public interface ICanTooltip
{
    public string Title { get; }

    public string Desc { get; }
}

[GlobalClass]
public partial class FollowTooltip : CanvasLayer
{
    public static FollowTooltip I { get; private set; }

    [Export] public Control TooltipContainer;

    [Export] public Control SubContainer;

    [Export] public Vector2 TooltipOffset = new Vector2(20, 20);

    [Export] private RichTextLabel TitleLabel { get; set; }

    [Export] private RichTextLabel DescLabel { get; set; }

    private ICanTooltip objCache = null;

    public override void _Ready()
    {
        I = this;
        TooltipContainer.Hide();
        TooltipContainer.MouseFilter = Control.MouseFilterEnum.Ignore;
    }

    public override void _Process(double delta)
    {
        if (TooltipContainer.Visible) UpdatePosition();
    }

    private void UpdatePosition()
    {
        Vector2 mousePos = GetViewport().GetMousePosition();

        Vector2 targetPos = mousePos + TooltipOffset;

        Vector2 screenSize = GetViewport().GetVisibleRect().Size;
        Vector2 tooltipSize = TooltipContainer.Size;

        if (targetPos.X + tooltipSize.X > screenSize.X)
        {
            targetPos.X = mousePos.X - tooltipSize.X - Offset.X;
        }

        if (targetPos.Y + tooltipSize.Y > screenSize.Y)
        {
            targetPos.Y = mousePos.Y - tooltipSize.Y - Offset.Y;
        }

        TooltipContainer.GlobalPosition = targetPos;
    }

    private void UpdateSize()
    {
        var contentSize = SubContainer.GetCombinedMinimumSize();
        TooltipContainer.Size = contentSize;
    }


    public void StartShow(ICanTooltip effect)
    {
        if (objCache != null && objCache != effect) return;
        objCache = effect;

        TitleLabel.Text = effect.Title;
        DescLabel.Text = effect.Desc;
        TooltipContainer.Show();

        UpdateSize();
        UpdatePosition();
    }

    public void EndShow(ICanTooltip effect)
    {
        if (objCache == null || objCache != effect) return;
        objCache = null;

        TooltipContainer.Hide();
    }
}