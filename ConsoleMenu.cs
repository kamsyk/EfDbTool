using System;
using System.Collections.Generic;
using System.Linq;
using static EfDbTool.DbControl;

namespace EfDbTool
{
    internal class ConsoleMenu
    {
        public static string ShowMenu(string prompt, Dictionary<string, string> options)
        {
            ArgumentNullException.ThrowIfNull(options);
            if (options.Count == 0)
            {
                throw new ArgumentException("The menu must contain at least one option.", nameof(options));
            }

            var menuItems = options.ToArray();
            int selectedIndex = 0;
            bool cursorVisible = !OperatingSystem.IsWindows() || Console.CursorVisible;
            ConsoleColor foregroundColor = Console.ForegroundColor;
            ConsoleColor backgroundColor = Console.BackgroundColor;

            try
            {
                Console.CursorVisible = false;
                Console.WriteLine();
                DisplayConsoleMsg(prompt + " ( Use ↑↓ arrow keys to navigate and Enter to select, or press an option key )", ConsoleMessageType.Confirmation);

                // Reserve the rows before recording their position, since newlines can scroll the terminal.
                for (int i = 0; i < menuItems.Length; i++)
                {
                    Console.WriteLine();
                }

                int menuStartRow = Console.CursorTop - menuItems.Length;
                for (int i = 0; i < menuItems.Length; i++)
                {
                    Console.SetCursorPosition(0, menuStartRow + i);
                    DrawMenuItem(GetMenuItemText(menuItems[i]), i == selectedIndex);
                }

                while (true)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                    int previousSelectedIndex = selectedIndex;
                    string? result = null;

                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            selectedIndex = selectedIndex == 0 ? menuItems.Length - 1 : selectedIndex - 1;
                            break;

                        case ConsoleKey.DownArrow:
                            selectedIndex = selectedIndex == menuItems.Length - 1 ? 0 : selectedIndex + 1;
                            break;

                        case ConsoleKey.Enter:
                            result = menuItems[selectedIndex].Key;
                            break;

                        default:
                            result = menuItems.FirstOrDefault(item =>
                                string.Equals(item.Key, keyInfo.KeyChar.ToString(), StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(item.Key, keyInfo.Key.ToString(), StringComparison.OrdinalIgnoreCase)).Key;
                            break;
                    }

                    if (result != null)
                    {
                        Console.SetCursorPosition(0, menuStartRow + menuItems.Length);
                        return result;
                    }

                    if (previousSelectedIndex != selectedIndex)
                    {
                        Console.SetCursorPosition(0, menuStartRow + previousSelectedIndex);
                        DrawMenuItem(GetMenuItemText(menuItems[previousSelectedIndex]), false);
                        Console.SetCursorPosition(0, menuStartRow + selectedIndex);
                        DrawMenuItem(GetMenuItemText(menuItems[selectedIndex]), true);
                    }
                }
            }
            finally
            {
                Console.ForegroundColor = foregroundColor;
                Console.BackgroundColor = backgroundColor;
                Console.CursorVisible = cursorVisible;
            }
        }

        private static void DrawMenuItem(string text, bool isSelected)
        {
            int width = Math.Max(0, Console.WindowWidth - 1);
            string line = $"{(isSelected ? "> " : "  ")}{text}";
            if (line.Length > width)
            {
                line = line.Substring(0, width);
            }

            ConsoleColor foregroundColor = Console.ForegroundColor;
            ConsoleColor backgroundColor = Console.BackgroundColor;
            if (isSelected)
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Black;
            }

            Console.Write(line.PadRight(width));
            Console.ForegroundColor = foregroundColor;
            Console.BackgroundColor = backgroundColor;
        }

        private static string GetMenuItemText(KeyValuePair<string, string> item)
        {
            return $"{item.Value} (Press '{item.Key}')";
        }
    }
}
