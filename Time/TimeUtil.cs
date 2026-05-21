namespace GodotUtil.Time;

public static class TimeUtil
{
    /// <summary>
    /// 将秒数转化为xx:xx形式的时间字符串，补全0
    /// </summary>
    /// <param name="seconds">秒数</param>
    /// <returns>转化后的字符串</returns>
    public static string ToTime2_2(this int seconds)
     => $"{seconds / 60:00}:{seconds % 60:00}";
}