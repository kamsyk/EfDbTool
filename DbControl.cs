using System;
using System.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EfDbTool
{
    internal class DbControl
    {
        public const ConsoleKey YesKey = ConsoleKey.Y;
        public const ConsoleKey NoKey = ConsoleKey.N;

        private const string ConfigUpdateDbConnectionString = "UpdateDbConnectionString";
        private const string ConfigMigrationFileName = "MigrationFieName";
        private const string ConfigMigrationProjectDirectory = "MigrationProjectDirectory";
        private const string ConfigDbLayerDirectory = "DbLayerDirectory";

        private const string ConsoleInfoPrefix = "[INFO]";
        private const string ConsoleErrorPrefix = "[ERROR]";
        private const string ConsoleConfirmationPrefix = "[CONFIRMATION]";
        private const string ConsoleOutputPrefix = "[OUTPUT]";

        private const ConsoleKey MigrationKey = ConsoleKey.M;
        private const ConsoleKey UpdateKey = ConsoleKey.U;
        private const ConsoleKey ExitKey = ConsoleKey.E;

        private static Configuration? _config = null;
        private static Configuration? _parentConfig = null;

        public enum ConsoleMessageType
        {
            Info,
            Error,
            Confirmation,
            Output,
        }

        public enum ActionType
        {
            Migration,
            Update,
            None,
        }

        public static string? MigrationFileName => GetAppConfigValue(ConfigMigrationFileName);
        public static string? MigrationProjectDirectory => GetAppConfigDirectory(ConfigMigrationProjectDirectory);
        public static string? DbLayerDirectory => GetAppConfigDirectory(ConfigDbLayerDirectory);
        public static string? UpdateDbConnectionString => GetConnectionString(ConfigUpdateDbConnectionString);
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

        public static void Run(string environmentName, string? parentEnvironmentName = null, ActionType actionType = ActionType.None, bool isSilentMode = false)
        {
            _config = GetConfigFile(environmentName);

            if (!string.IsNullOrEmpty(parentEnvironmentName))
            {
                _parentConfig = GetConfigFile(parentEnvironmentName);
            }

            if (actionType == ActionType.Migration)
            {
                DbMigration.CreateMigrations(isSilentMode);
                return;
            }
            else if (actionType == ActionType.Update)
            {
                DbUpdate.UpdateDb(UpdateDbConnectionString, isSilentMode);
                return;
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
            var selectedItemKey = ConsoleMenu.ShowMenu(prompt, options);

            switch (selectedItemKey)
            {
                case "M":
                    DbMigration.CreateMigrations(isSilentMode);
                    break;
                case "U":
                    DbUpdate.UpdateDb(UpdateDbConnectionString, isSilentMode);
                    break;
                case "E":
                    Environment.Exit(0);
                    break;
                default:
                    DisplayConsoleMsg("Invalid selection. Exiting the application.", ConsoleMessageType.Error);
                    break;
            }
        }

        public static bool Confirmation(string confirmationMessage)
        {
            DisplayConsoleMsg(confirmationMessage, ConsoleMessageType.Confirmation);
            string? input;

            if (Console.IsInputRedirected)
            {
                input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("No input received. Defaulting to 'n'.");
                    return false;
                }
            }
            else
            {
                input = Console.ReadLine();
            }

            input = input?.Trim().ToLower();
            while (input != "y" && input != "n")
            {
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

        /// <summary>
        /// Gets a directory path from the config. Relative paths are resolved against
        /// the directory of the config file that defines the value.
        /// </summary>
        private static string? GetAppConfigDirectory(string key)
        {
            var (value, sourceConfig) = GetAppConfigValueWithSource(key);
            if (string.IsNullOrEmpty(value) || sourceConfig == null)
            {
                return value;
            }

            if (Path.IsPathRooted(value))
            {
                return value;
            }

            var configDirectory = Path.GetDirectoryName(sourceConfig.FilePath) ?? Directory.GetCurrentDirectory();
            return Path.GetFullPath(Path.Combine(configDirectory, value));
        }

        private static (string? Value, Configuration? Source) GetAppConfigValueWithSource(string key)
        {
            if (_config == null)
            {
                return (null, null);
            }

            var value = _config.AppSettings.Settings[key]?.Value;
            if (!string.IsNullOrEmpty(value))
            {
                return (value, _config);
            }

            if (_parentConfig != null)
            {
                value = _parentConfig.AppSettings.Settings[key]?.Value;
                if (!string.IsNullOrEmpty(value))
                {
                    return (value, _parentConfig);
                }
            }

            return (value, null);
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

        private static string? GetConnectionString(string key)
        {
            if (_config == null)
            {
                return null;
            }

            var value = _config.ConnectionStrings.ConnectionStrings[key];
            if (string.IsNullOrEmpty(value?.ConnectionString) && _parentConfig != null)
            {
                value = _parentConfig.ConnectionStrings.ConnectionStrings[key];
            }

            return value?.ConnectionString;
        }
    }
}
