using System;
using System.Collections.Generic;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace ConsoleApp.Menu
{
    public static class MenuHelper
    {
        public static void PrintHeader(string title)
        {
            try { Console.Clear(); } catch { Console.WriteLine(); }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {title,-48}║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void PrintSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[✓] " + msg);
            Console.ResetColor();
        }

        public static void PrintError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[✗] " + msg);
            Console.ResetColor();
        }

        public static void PrintInfo(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[i] " + msg);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static int ReadInt(string prompt, int min, int max)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
                    return result;
                PrintError($"Введіть число від {min} до {max}");
            }
        }

        public static string ReadNonEmpty(string prompt)
        {
            string? input;
            while (true)
            {
                Console.Write(prompt);
                input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                PrintError("Поле не може бути порожнім.");
            }
        }

        public static T? SelectFromList<T>(List<T> list, Func<T, string> display, string prompt) where T : class
        {
            if (list.Count == 0)
            {
                PrintError("Список порожній.");
                return null;
            }
            for (int i = 0; i < list.Count; i++)
                Console.WriteLine($"  {i + 1}. {display(list[i])}");
            int idx = ReadInt(prompt, 1, list.Count);
            return list[idx - 1];
        }
    }
}
