using System;
using System.Collections.Generic;
using Godot;

namespace GodotUtil.Random;

public record class RollEntry(object data, int weight);

public class RollBag
{
    private List<RollEntry> randomItems = new();

    public void Add(object data, int weight) => randomItems.Add(new(data, weight));

    public int Count => randomItems.Count;

    public T Fetch<T>() where T : class => randomItems.RandomFetchWeighted(t => t.weight).data as T;
}

public static class RollSelect
{
    private static System.Random random = new();

    public static float R(float min, float max) => min + (float)random.NextDouble() * (max - min);

    public static float R(float max = 1f) => (float)random.NextDouble() * max;

    /// <summary>
    /// 配合?运算符以简易执行概率判定执行的函数
    /// </summary>
    public static T Judge<T>(this T obj, float chance) where T : class
        => random.NextDouble() < chance ? obj : null;

    /// <summary>
    /// 概率检定
    /// </summary>
    public static bool Judge(float chance) => random.NextDouble() < chance;

    /// <summary>
    /// 随机取整，小数为向上概率
    /// </summary>
    public static int RandomRound(this float @float)
    {
        float ceil = MathF.Ceiling(@float);
        return (int)(ceil + (Judge(@float - ceil) ? 1 : 0));
    }

    /// <summary>
    /// 放回随机取元素
    /// </summary>
    public static T RandomGet<T>(this IList<T> target)
        => target.Count == 0 ? default : target[random.Next(target.Count)];

    /// <summary>
    /// 不放回随机取元素
    /// </summary>
    public static T RandomFetch<T>(this IList<T> target)
    {
        if (target.Count == 0) return default;
        var item = target[random.Next(target.Count)];
        target.Remove(item);
        return item;
    }

    /// <summary>
    /// 随机浮点带权采样
    /// </summary>
    public static T RandomFetchWeighted<T>(this IList<T> target, Func<T, float> weightSelector)
    {
        if (target.Count == 0) return default;

        float totalWeight = 0;
        foreach (var item in target) totalWeight += weightSelector(item);

        float roll = (float)random.NextDouble();
        float currentSum = 0;

        for (int i = 0; i < target.Count; i++)
        {
            currentSum += weightSelector(target[i]);
            if (roll < currentSum / totalWeight)
            {
                T selected = target[i];
                target.RemoveAt(i);
                return selected;
            }
        }

        return target.RandomFetch();
    }

    /// <summary>
    /// 随机带权采样
    /// </summary>
    public static T RandomFetchWeighted<T>(this IList<T> target, Func<T, int> weightSelector)
    {
        if (target.Count == 0) return default;

        int totalWeight = 0;
        foreach (var item in target) totalWeight += weightSelector(item);

        int roll = random.Next(0, totalWeight - 1);
        int currentSum = 0;

        for (int i = 0; i < target.Count; i++)
        {
            currentSum += weightSelector(target[i]);
            if (roll < currentSum)
            {
                T selected = target[i];
                target.RemoveAt(i);
                return selected;
            }
        }

        return target.RandomFetch();
    }

    /// <summary>
    /// 随机带权采样
    /// </summary>
    public static T RandomFetchWeighted<T>(this IDictionary<T, int> dict)
    {
        if (dict.Count == 0) return default;

        int totalWeight = 0;
        foreach (var weight in dict.Values) totalWeight += weight;

        int roll = GD.RandRange(0, totalWeight - 1);
        int currentSum = 0;

        T selected = default;
        foreach (var kvp in dict)
        {
            currentSum += kvp.Value;
            if (roll < currentSum)
            {
                selected = kvp.Key;
                break;
            }
        }

        dict.Remove(selected);
        return selected;
    }

    /// <summary>
    /// 圆形随机采样
    /// </summary>
    public static Vector2 RandomSample(this Vector2 center, float radius)
    {
        float angle = (float)random.NextDouble() * Mathf.Tau;
        float r = radius * Mathf.Sqrt((float)random.NextDouble());
        return center + Vector2.FromAngle(angle) * r;
    }
}
