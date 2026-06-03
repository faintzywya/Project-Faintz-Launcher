using YourLauncher.Core;

namespace YourLauncher.UI
{
    public static class Menu
    {
        public static void Show()
        {
            Console.Clear();
            Console.WriteLine("=== Faintz Launcher ===");
            Console.WriteLine("1. Launch Game");
            Console.WriteLine("2. Reload Config");
            Console.WriteLine("3. Exit");
            Console.WriteLine();
            Console.Write("Select an option: ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Launcher.LaunchGame();
                    break;

                case "2":
                    Config.Load();
                    Console.WriteLine("Config reloaded.");
                    break;

                case "3":
                    Console.WriteLine("Exiting launcher...");
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
            Show();
        }
