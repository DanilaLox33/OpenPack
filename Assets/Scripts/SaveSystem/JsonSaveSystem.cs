using System.IO;
using UnityEngine;

public sealed class JsonSaveSystem : ISaveSystem
{
    public void Save<TValue>(TValue value)
    {
        var json = JsonUtility.ToJson(value);
        var typeName = value.GetType().Name;
        var filePath = Path.Combine(Application.persistentDataPath, $"{typeName}.json");

        File.WriteAllText(filePath, json);
    }

    public TValue Load<TValue>()
    {
        var filePath = Path.Combine(Application.persistentDataPath, $"{typeof(TValue)}.json");

        if (File.Exists(filePath))
        {
            using var streamReader = new StreamReader(filePath);
            var json = streamReader.ReadToEnd();
            var value = JsonUtility.FromJson<TValue>(json);
            return value;
        }

        return default;
    }

    public void SaveForKey<TValue>(TValue value, string key)
    {
        var json = JsonUtility.ToJson(value);
        var filePath = Path.Combine(Application.persistentDataPath, $"{key}.json");

        File.WriteAllText(filePath, json);
    }

    public TValue LoadForKey<TValue>(string key)
    {
        var filePath = Path.Combine(Application.persistentDataPath, $"{key}.json");

        if (File.Exists(filePath))
        {
            using var streamReader = new StreamReader(filePath);
            var json = streamReader.ReadToEnd();
            var value = JsonUtility.FromJson<TValue>(json);
            return value;
        }

        return default;
    }
}