using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveSystem
{
    static string JsonPath => Path.Combine(Application.persistentDataPath, "player.json");
    static string LegacyPath => Path.Combine(Application.persistentDataPath, "player.properties");

    public static void SaveDataPlayer(int[] saveStats, string[] saveStatsDate, int coin, List<int> ballsBought, int nomberOfCurrentBall)
    {
        var data = new SaveStats(saveStats, saveStatsDate, coin, ballsBought, nomberOfCurrentBall);
        try
        {
            File.WriteAllText(JsonPath, JsonUtility.ToJson(data));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not save player data: " + e.Message);
        }
    }

    public static SaveStats LoadDataPlayer()
    {
        try
        {
            if (File.Exists(JsonPath))
                return JsonUtility.FromJson<SaveStats>(File.ReadAllText(JsonPath));

            // Progress saved by older versions used BinaryFormatter; read it once, the next save writes JSON.
            if (File.Exists(LegacyPath))
            {
#pragma warning disable SYSLIB0011
                using (var stream = new FileStream(LegacyPath, FileMode.Open))
                    return new BinaryFormatter().Deserialize(stream) as SaveStats;
#pragma warning restore SYSLIB0011
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not load player data: " + e.Message);
        }
        return null;
    }
}
