using Godot.Collections;
using Godot;
using GodotUtil.Serialize;

namespace GodotUtil;

[GlobalClass]
public partial class TextureFont : ConfigObject
{
    [Export] public Dictionary<char, Texture2D> Function { get; set; }

}