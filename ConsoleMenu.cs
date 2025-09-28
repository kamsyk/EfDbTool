using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EfDbTool.DbControl;

namespace EfDbTool
{
    internal class ConsoleMenu
    {
        public static string ShowMenu(string prompt, Dictionary<string, string> options)
        {
            int selectedIndex = 0;
            int previousSelectedIndex = -1;
            ConsoleKey keyPressed;

            Console.CursorVisible = false;

            Console.WriteLine();

            // Initial display
            DisplayConsoleMsg(prompt + " ( Use ↑↓ arrow keys to navigate and Enter to select or press key )", ConsoleMessageType.Confirmation);

            int menuStartRow = Console.CursorTop;

            // Display all options initially
            for (int i = 0; i < options.Count; i++)
            {
                DrawMenuItem(i, GetMenuItemText(options.ElementAt(i)), i == selectedIndex);
            }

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
                        break;

                    default:
                        continue;
                }

                // Only redraw if selection changed
                if (previousSelectedIndex != selectedIndex && keyPressed != ConsoleKey.Enter)
                {
                    // Redraw the previously selected item (unselected)
                    Console.SetCursorPosition(0, menuStartRow + previousSelectedIndex);
                    DrawMenuItem(previousSelectedIndex, GetMenuItemText(options.ElementAt(previousSelectedIndex)), false);

                    // Redraw the newly selected item (selected)
                    Console.SetCursorPosition(0, menuStartRow + selectedIndex);
                    DrawMenuItem(selectedIndex, GetMenuItemText(options.ElementAt(selectedIndex)), true);
                }
            }
            while (keyPressed != ConsoleKey.Enter && !options.ContainsKey(keyPressed.ToString()));

            Console.SetCursorPosition(0, menuStartRow + options.Count);

            Console.CursorVisible = true;

            if (keyPressed == ConsoleKey.Enter)
            {
                return options.ElementAt(selectedIndex).Key;
            }
            else
            {
                return keyPressed.ToString();
            }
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

        private static string GetMenuItemText(KeyValuePair<string, string> item)
        {
            return $"{item.Value} (Press '{item.Key}')";
        }
    }
}
