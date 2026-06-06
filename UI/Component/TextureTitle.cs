using Godot;
using Godot.Collections;

namespace GodotUtil.UI.Component;

[GlobalClass]
public partial class TextureTitle : TextureRect
{
    [Export] private Array<Texture2D> Icons { get; set; }

    public void Set(int index)
    {
        var clamp = Mathf.Clamp(index, 0, Icons.Count);
        Texture = Icons[clamp];
    }
}