using System.Collections.Generic;
using System.Text;
using Godot;

namespace GodotUtil.Serialize;

[GlobalClass]
public abstract partial class ConfigObject : Resource
{
    protected static string GetPath<T>() where T : ConfigObject => $"res://Assets/Config/{typeof(T).Name}.tres";

    public static string DirPath<T>() where T : ConfigObject => $"res://Assets/Config/{typeof(T).Name.Replace("Config", "")}";

    private static Dictionary<string, ConfigObject> configCache = new();

    protected static string ConcatPath<T>(params object[] path) where T : ConfigObject
    {
        StringBuilder sb = new(DirPath<T>());
        foreach (var p in path) sb.Append($"/{p}");
        return sb.ToString();
    }

    private static void RecursiveSearch<T>(string path, List<T> results) where T : ConfigObject
    {
        using var dir = DirAccess.Open(path);

        dir.ListDirBegin();
        string fileName = dir.GetNext();

        while (fileName != "")
        {
            if (fileName == "." || fileName == "..")
            {
                fileName = dir.GetNext();
                continue;
            }

            string fullPath = path.PathJoin(fileName);

            if (dir.CurrentIsDir()) RecursiveSearch(fullPath, results);
            else
            {
                if (fileName.EndsWith(".tres") || fileName.EndsWith(".res") || fileName.Contains(".remap"))
                {
                    string resourcePath = fullPath.Replace(".remap", "");

                    var res = GD.Load<Resource>(resourcePath);
                    if (res is T targetConfig) results.Add(targetConfig);
                }
            }
            fileName = dir.GetNext();
        }
    }

    /// <summary>
    /// 获取所有的配置
    /// <param name="path">路径列表，从Assets/T开始</param>
    public static List<T> GetAll<T>(params string[] path) where T : ConfigObject
    {
        List<T> results = new();
        RecursiveSearch(ConcatPath<T>(path), results);

        return results;
    }

    /// <summary>
    /// 获取单个配置
    /// </summary>
    /// <param name="path">路径列表，从Assets/T开始</param>
    /// <returns></returns>
    public static T Get<T>(params object[] path) where T : ConfigObject
    {
        string key = typeof(T).Name;
        var item = ResourceLoader.Load<T>(ConcatPath<T>(path) + ".tres");

        //TODO  加入缓存
        return item;
    }

    /// <summary>
    /// 获取单例配置，有缓存
    /// </summary>
    public static T I<T>() where T : ConfigObject
    {
        string key = typeof(T).Name;
        if (!configCache.ContainsKey(key))
        {
            var item = ResourceLoader.Load<T>(GetPath<T>());
            if (item == null) return null;

            configCache[key] = item;
        }

        return configCache[key] as T ?? null;
    }


}