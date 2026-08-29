using System;
using System.IO;
using UnityEngine;

namespace LegacyOfWar.Core
{
    public static class SaveSystem
    {
        private const string SaveFileName = "savegame.json";

        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static void Save(GameState state)
        {
            state.lastSaveUtcTicks = GameClock.UtcNowTicks;
            var json = JsonUtility.ToJson(state, true);

            try
            {
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"LegacyOfWar: failed to write save file: {ex.Message}");
            }
        }

        public static GameState Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                {
                    return null;
                }

                var json = File.ReadAllText(SavePath);
                return JsonUtility.FromJson<GameState>(json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"LegacyOfWar: failed to read save file: {ex.Message}");
                return null;
            }
        }

        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
    }
}
