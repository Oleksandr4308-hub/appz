using System;
using Domain.Entities;
using Domain.Enums;

namespace ConsoleApp.Menu
{
    public class EquipmentMenu
    {
        private readonly AppState _state;

        public EquipmentMenu(AppState state) { _state = state; }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                MenuHelper.PrintHeader("УПРАВЛІННЯ ОБЛАДНАННЯМ");
                Console.WriteLine("  1. Додати обладнання");
                Console.WriteLine("  2. Переглянути обладнання");
                Console.WriteLine("  0. Назад");
                Console.Write("\nОберіть: ");

                switch (Console.ReadLine())
                {
                    case "1": AddEquipment(); break;
                    case "2": ViewEquipment(); break;
                    case "0": back = true; break;
                    default: MenuHelper.PrintError("Невірний вибір."); MenuHelper.Pause(); break;
                }
            }
        }

        private void AddEquipment()
        {
            MenuHelper.PrintHeader("ДОДАТИ ОБЛАДНАННЯ");
            Console.WriteLine("Тип обладнання:");
            Console.WriteLine("  1. PC (комп'ютер)");
            Console.WriteLine("  2. Laptop (ноутбук)");
            Console.WriteLine("  3. Audio (аудіо-обладнання)");
            Console.WriteLine("  4. Laboratory (лабораторія)");
            int choice = MenuHelper.ReadInt("Вибір: ", 1, 4);

            var type = choice switch
            {
                1 => EquipmentType.PC,
                2 => EquipmentType.Laptop,
                3 => EquipmentType.Audio,
                _ => EquipmentType.Laboratory
            };

            string name = MenuHelper.ReadNonEmpty("Назва (напр. 'Лабораторний ПК'): ");
            _state.Equipment.Add(new Equipment(type, name));
            MenuHelper.PrintSuccess($"Обладнання '{name}' ({type}) додане.");
            MenuHelper.Pause();
        }

        private void ViewEquipment()
        {
            MenuHelper.PrintHeader("СПИСОК ОБЛАДНАННЯ");
            if (_state.Equipment.Count == 0)
            {
                MenuHelper.PrintInfo("Обладнання не додане.");
            }
            else
            {
                Console.WriteLine($"  {"Назва",-30} {"Тип",-15}");
                Console.WriteLine(new string('-', 48));
                foreach (var e in _state.Equipment)
                    Console.WriteLine($"  {e.Name,-30} {e.Type,-15}");
            }
            MenuHelper.Pause();
        }
    }
}
