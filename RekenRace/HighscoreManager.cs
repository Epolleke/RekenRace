using System;
using System.IO;
using System.Text.Json;

namespace RekenRace
{
    public static class HighscoreManager
    {
        private static readonly string filePath = "highscore.json";

        public static Highscore LoadHighscore()
        {
            if (!File.Exists(filePath)) return null;

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Highscore>(json);
        }

        public static void SaveHighscore(Highscore highscore)
        {
            string json = JsonSerializer.Serialize(highscore, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}
