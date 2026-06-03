using System.Text.Json;

namespace YourLauncher.Core
{
    public static class Config
    {
        public static string GamePath { get; private set; }

        public static void Load()
        {
            Console.WriteLine("Loading Faintz Launcher config...");

            string json = File.ReadAllText("appsettings.json");
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            GamePath = data["GamePath"];

            Console.WriteLine($"GamePath loaded: {GamePath}");
        }
    }
}
