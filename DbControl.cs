using System;
using System.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EfDbTool
{
    internal class DbControl
    {
        public const ConsoleKey YesKey = ConsoleKey.Y;
        public const ConsoleKey NoKey = ConsoleKey.N;

        private const string ConfigUpdateDbMsSqlConnectionString = "UpdateDbMsSqlConnectionString";
        private const string ConfigDbModelDirectory = "DbModelDirectory";

        private const string ConsoleInfoPrefix = "[INFO]";
        private const string ConsoleErrorPrefix = "[ERROR]";
        private const string ConsoleConfirmationPrefix = "[CONFIRMATION]";
        private const string ConsoleOutputPrefix = "[OUTPUT]";

        private const ConsoleKey MigrationKey = ConsoleKey.M;
        private const ConsoleKey UpdateKey = ConsoleKey.U;
        private const ConsoleKey ExitKey = ConsoleKey.E;

        private const string ConfigMigrationFileName = "MigrationFieName";

        private static Configuration? _config = null;
        private static Configuration? _parentConfig = null;

        public enum ConsoleMessageType
        {
            Info,
            Error,
            Confirmation,
            Output,
        }

        public static string? MigrationFileName => GetAppConfigValue(ConfigMigrationFileName);

        public static string? DbModelDirectory => GetAppConfigValue(ConfigDbModelDirectory);

        public static string? UpdateDbMsSqlConnectionString => GetConnectionString(ConfigUpdateDbMsSqlConnectionString);

        public static void DisplayConsoleMsg(string consoleMsg, ConsoleMessageType consoleMessageType)
        {
            if (consoleMessageType == ConsoleMessageType.Error)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"{ConsoleErrorPrefix}");
                Console.ResetColor();
                Console.WriteLine($" {consoleMsg}");
            }
            else if (consoleMessageType == ConsoleMessageType.Confirmation)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{ConsoleConfirmationPrefix}");
                Console.ResetColor();
                Console.WriteLine($" {consoleMsg}");
            }
            else if (consoleMessageType == ConsoleMessageType.Output)
            {
                Console.Write($"{ConsoleOutputPrefix}");
                Console.ResetColor();
                Console.WriteLine($" {consoleMsg}");
            }
            else
            {
                Console.ResetColor();
                Console.Write($"{ConsoleInfoPrefix}");
                Console.WriteLine($" {consoleMsg}");
            }
        }

        public static void Run(string environmentName, string? parentEnvironmentName = null, bool isSilentMode = false)
        {
            _config = GetConfigFile(environmentName);

            if (!string.IsNullOrEmpty(parentEnvironmentName))
            {
                _parentConfig = GetConfigFile(parentEnvironmentName);
            }

            var options = new Dictionary<string, string>
            {
                { MigrationKey.ToString(), "DB Migration" },
                { UpdateKey.ToString(), "DB Update" },
                { ExitKey.ToString(), "Exit" },
            };
            var welcomeMessage = _config?.AppSettings.Settings["WelcomeMessage"]?.Value ?? "Welcome to the DbTool v.{0}";
            welcomeMessage = string.Format(welcomeMessage, environmentName);
            DisplayConsoleMsg(welcomeMessage, ConsoleMessageType.Info);

            var prompt = "Select action";
            var selectedItemKey = ShowMenu(prompt, options);

            switch (selectedItemKey)
            {
                case "M":
                    DbMigration.CreateMigrations(isSilentMode);
                    break;
                case "U":
                    DbUpdate.UpdateDb(UpdateDbMsSqlConnectionString, isSilentMode);
                    break;
                case "E":
                    Environment.Exit(0);
                    break;
                default:
                    DisplayConsoleMsg("Invalid selection. Exiting the application.", ConsoleMessageType.Error);
                    break;
            }
        }

        /*public static string ShowMenu(string message, Dictionary<string, string> options)
        {
            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                DisplayConsoleMsg(message, ConsoleMessageType.Info);
                string strMsg = $"Use Up/Down arrows to navigate and Enter to select an option or enter{Environment.NewLine}"
                    + $"       '{MigrationKey}' for DB Migration or{Environment.NewLine}"
                    + $"       '{UpdateKey}' for DB Update or{Environment.NewLine}"
                    + $"       '{ExitKey}' for Exit :";
                DisplayConsoleMsg(strMsg, ConsoleMessageType.Confirmation);

                for (int i = 0; i < options.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {options.ElementAt(i).Value}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options.ElementAt(i).Value}");
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Count - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Count - 1) ? 0 : selectedIndex + 1;
                }
            }
            while (key != ConsoleKey.Enter && key != MigrationKey && key != UpdateKey && key != ExitKey);

            if (key == MigrationKey || key == UpdateKey || key == ExitKey)
            {
                return key.ToString();
            }

            return options.ElementAt(selectedIndex).Key;
        }*/

        /*public static string ShowMenu(string message, Dictionary<string, string> options)
        {
            int selectedIndex = 0;
            ConsoleKey key;

            // Clear console only once at the beginning
            ////Console.Clear();

            // Display static content once
            DisplayConsoleMsg(message, ConsoleMessageType.Confirmation);

            // Store the cursor position where menu options start
            int menuStartTop = Console.CursorTop;

            do
            {
                // Move cursor back to menu start position
                Console.SetCursorPosition(0, menuStartTop);

                // Display menu options
                for (int i = 0; i < options.Count; i++)
                {
                    // Clear the current line
                    Console.Write(new string(' ', Console.WindowWidth - 1));
                    Console.SetCursorPosition(0, Console.CursorTop);

                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {options.ElementAt(i).Value}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options.ElementAt(i).Value}");
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Count - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Count - 1) ? 0 : selectedIndex + 1;
                }
            }
            while (key != ConsoleKey.Enter && key != MigrationKey && key != UpdateKey && key != ExitKey);

            if (key == MigrationKey || key == UpdateKey || key == ExitKey)
            {
                return key.ToString();
            }

            return options.ElementAt(selectedIndex).Key;
        }*/

        public static string ShowMenu(string prompt, Dictionary<string, string> options)
        {
            int selectedIndex = 0;
            int previousSelectedIndex = -1;
            ConsoleKey keyPressed;

            Console.CursorVisible = false;

            Console.WriteLine();

            // Initial display
            DisplayConsoleMsg(prompt, ConsoleMessageType.Confirmation);
            Console.WriteLine("Use ↑↓ arrow keys to navigate and Enter to select or press key");
            ////Console.WriteLine();

            int menuStartRow = Console.CursorTop;

            // Display all options initially
            for (int i = 0; i < options.Count; i++)
            {
                DrawMenuItem(i, options.ElementAt(i).Value, i == selectedIndex);
            }

            ////Console.WriteLine();
            ////Console.WriteLine("Use ↑↓ arrow keys to navigate and Enter to select");

            do
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                keyPressed = keyInfo.Key;

                previousSelectedIndex = selectedIndex;

                // Handle navigation
                switch (keyPressed)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = selectedIndex == 0 ? options.Count - 1 : selectedIndex - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex = selectedIndex == options.Count - 1 ? 0 : selectedIndex + 1;
                        break;

                    case ConsoleKey.Enter:
                        break; // Exit loop

                    default:
                        continue; // Ignore other keys
                }

                // Only redraw if selection changed
                if (previousSelectedIndex != selectedIndex && keyPressed != ConsoleKey.Enter)
                {
                    // Redraw the previously selected item (unselected)
                    Console.SetCursorPosition(0, menuStartRow + previousSelectedIndex);
                    DrawMenuItem(previousSelectedIndex, options.ElementAt(previousSelectedIndex).Value, false);

                    // Redraw the newly selected item (selected)
                    Console.SetCursorPosition(0, menuStartRow + selectedIndex);
                    DrawMenuItem(selectedIndex, options.ElementAt(selectedIndex).Value, true);
                }

            } while (keyPressed != ConsoleKey.Enter);

            ////Console.SetCursorPosition(0, Console.WindowHeight - 1);
            ////Console.SetCursorPosition(0, 2);
            Console.SetCursorPosition(0, menuStartRow + options.Count);

            Console.CursorVisible = true;
            return options.ElementAt(selectedIndex).Key;
        }

        private static void DrawMenuItem(int index, string text, bool isSelected)
        {
            // Clear the line first
            Console.Write(new string(' ', Console.WindowWidth - 1));
            Console.SetCursorPosition(0, Console.CursorTop);

            if (isSelected)
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine($"> {text}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"  {text}");
            }
        }


        public static bool Confirmation(string confirmationMessage)
        {
            DisplayConsoleMsg(confirmationMessage, ConsoleMessageType.Confirmation);
            string? input;

            if (Console.IsInputRedirected)
            {
                input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) {
                    Console.WriteLine("No input received. Defaulting to 'n'.");
                    return false;
                }
            } else {
                input = Console.ReadLine();
            }

            input = input?.Trim().ToLower();
            while (input != "y" && input != "n") {
                Console.WriteLine("Please enter 'y' or 'n'");
                input = Console.ReadLine()?.Trim().ToLower();
            }

            return input == "y";
        }

        public static void HandleError(Exception ex)
        {
            DisplayConsoleMsg($"An Error Occurred: {ex.ToString()}", ConsoleMessageType.Error);
            Environment.Exit(0);
        }

        private static Configuration GetConfigFile(string environmentName)
        {
            var configFile = $"App.{environmentName}.config";

            var map = new ExeConfigurationFileMap { ExeConfigFilename = configFile };
            var config = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);

            return config;
        }

        private static string? GetAppConfigValue(string key)
        {
            if (_config == null)
            {
                return null;
            }

            var value = _config.AppSettings.Settings[key]?.Value;
            if (string.IsNullOrEmpty(value) && _parentConfig != null)
            {
                value = _parentConfig.AppSettings.Settings[key]?.Value;
            }

            return value;
        }

        private static string? GetConnectionString(string strKey)
        {
            if (_config == null)
            {
                return null;
            }

            if (_config.ConnectionStrings.ConnectionStrings[strKey] == null) {
                return null;
            }

            return _config.ConnectionStrings.ConnectionStrings[strKey].ConnectionString;
        }
    }
}
