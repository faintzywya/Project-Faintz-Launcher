using System.Diagnostics;

namespace YourLauncher.Services
{
    public static class ProcessService
    {
        public static void StartProcess(string path)
        {
            Console.WriteLine($"Trying to start: {path}");

            if (!File.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Game file not found at the specified path.");
                Console.ResetColor();
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Game launched successfully!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Failed to launch game: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
