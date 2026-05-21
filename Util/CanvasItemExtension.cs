using Godot;

namespace GodotUtil.Util;

public static class CanvasItemExtension
{
    public static Vector2 GetPos(this CanvasItem item) =>
        (Vector2)item.Get("position");

    public static void SetPos(this CanvasItem item, Vector2 value) =>
        item.Set("position", value);

    public static Vector2 GetGlobalPos(this CanvasItem item) =>
        (Vector2)item.Get("global_position");

    public static void SetGlobalPos(this CanvasItem item, Vector2 value) =>
        item.Set("global_position", value);

    public static Vector2 GetScale(this CanvasItem item) =>
        (Vector2)item.Get("scale");
    public static void SetScale(this CanvasItem item, Vector2 value) =>
        item.Set("scale", value);

    public static float GetRot(this CanvasItem item) =>
        (float)item.Get("rotation_degrees");
    public static void SetRot(this CanvasItem item, float value) =>
        item.Set("rotation_degrees", value);
}