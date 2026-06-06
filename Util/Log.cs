using System;
using System.IO;
using System.Runtime.CompilerServices;
using Godot;

namespace GodotUtil.Util;

public static class Log
{
    private static string FILE_C = "white";

    private static string LINE_C = "teal";

    private static string TIME_C = "sienna";

    private static string TIME_E = "red";

    private static string TIME_I = "chartreuse";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string BBColor(this object obj, string color) => $"[color={color}]{obj}[/color]";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Timestamp()
    {
        var timeSpan = TimeSpan.FromMilliseconds(Godot.Time.GetTicksMsec());
        return timeSpan.ToString(@"mm\:ss\.fff");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Write(object obj, string file, int line, string msg, string msgColor)
    {
        GD.PrintRich($"[{msg.BBColor(msgColor)}]{Path.GetFileNameWithoutExtension(file).BBColor(FILE_C)}:{line.BBColor(LINE_C)} {obj}");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Time(object message, [CallerLineNumber] int line = 0, [CallerFilePath] string file = "")
    {
        Write(message, file, line, Timestamp(), TIME_C);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Err(object message, [CallerLineNumber] int line = 0, [CallerFilePath] string file = "")
    {
        Write(message, file, line, "Error", TIME_E);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Info(object message, [CallerLineNumber] int line = 0, [CallerFilePath] string file = "")
    {
        Write(message, file, line, Timestamp(), TIME_I);
    }
}