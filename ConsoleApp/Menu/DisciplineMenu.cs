using System;
using System.Collections.Generic;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace ConsoleApp.Menu
{
    public class DisciplineMenu
    {
        private readonly AppState _state;

        public DisciplineMenu(AppState state) { _state = state; }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                MenuHelper.PrintHeader("УПРАВЛІННЯ ДИСЦИПЛІНАМИ");
                Console.WriteLine("  1. Оберіть дисципліну та проводьте заняття");
                Console.WriteLine("  2. Зареєструвати групу на дисципліну");
                Console.WriteLine("  0. Назад");
                Console.Write("\nОберіть: ");

                switch (Console.ReadLine())
                {
                    case "1": SelectDisciplineAndAct(); break;
                    case "2": RegisterGroup(); break;
                    case "0": back = true; break;
                    default: MenuHelper.PrintError("Невірний вибір."); MenuHelper.Pause(); break;
                }
            }
        }

        private void SelectDisciplineAndAct()
        {
            MenuHelper.PrintHeader("ОБЕРІТЬ ДИСЦИПЛІНУ");
            var discipline = MenuHelper.SelectFromList(
                _state.Disciplines,
                d => $"{d.Name} (курси: {string.Join(",", d.AllowedCourses)}, обладнання: {string.Join(",", d.RequiredEquipment)})",
                "Вибір: "
            );
            if (discipline == null) { MenuHelper.Pause(); return; }

            DisciplineActionMenu(discipline);
        }

        private void DisciplineActionMenu(Discipline discipline)
        {
            bool back = false;
            while (!back)
            {
                MenuHelper.PrintHeader($"ДИСЦИПЛІНА: {discipline.Name.ToUpper()}");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write("  Допустимі активності: ");
                Console.ResetColor();
                Console.WriteLine(string.Join(", ", discipline.Activities));
                Console.WriteLine();
                Console.WriteLine("  1. Провести активність (лекція/лаб/практика...)");
                Console.WriteLine("  2. Провести МКР (Модульна контрольна)");
                Console.WriteLine("  3. Провести Екзамен");
                Console.WriteLine("  4. Виставити залік автоматом");
                Console.WriteLine("  0. Назад");
                Console.Write("\nОберіть: ");

                switch (Console.ReadLine())
                {
                    case "1": ConductActivity(discipline); break;
                    case "2": TakeMkr(discipline); break;
                    case "3": TakeExam(discipline); break;
                    case "4": GiveCredit(discipline); break;
                    case "0": back = true; break;
                    default: MenuHelper.PrintError("Невірний вибір."); MenuHelper.Pause(); break;
                }
            }
        }

        private void ConductActivity(Discipline discipline)
        {
            MenuHelper.PrintHeader($"АКТИВНІСТЬ — {discipline.Name}");

            Console.WriteLine("Оберіть групу:");
            var group = MenuHelper.SelectFromList(_state.Groups, g => $"{g.Name} (Курс {g.CourseYear}, {g.TotalStudents} студ.)", "Вибір: ");
            if (group == null) { MenuHelper.Pause(); return; }

            Console.WriteLine("\nОберіть тип активності:");
            var activities = discipline.Activities;
   
            var filtered = activities.FindAll(a =>
                a != ActivityType.ModularTest && a != ActivityType.Exam && a != ActivityType.Credit);

            if (filtered.Count == 0) { MenuHelper.PrintError("Немає доступних активностей."); MenuHelper.Pause(); return; }

            for (int i = 0; i < filtered.Count; i++)
                Console.WriteLine($"  {i + 1}. {filtered[i]}");
            int idx = MenuHelper.ReadInt("Вибір: ", 1, filtered.Count);
            var activity = filtered[idx - 1];

            var equipment = SelectEquipment();
            discipline.ConductActivity(activity, group, equipment);
            MenuHelper.Pause();
        }

        private void TakeMkr(Discipline discipline)
        {
            MenuHelper.PrintHeader($"МКР — {discipline.Name}");
            Console.WriteLine("Оберіть групу:");
            var group = MenuHelper.SelectFromList(_state.Groups, g => $"{g.Name} (Курс {g.CourseYear})", "Вибір: ");
            if (group == null) { MenuHelper.Pause(); return; }
            discipline.TakeModularTest(group);
            MenuHelper.Pause();
        }

        private void TakeExam(Discipline discipline)
        {
            MenuHelper.PrintHeader($"ЕКЗАМЕН — {discipline.Name}");
            Console.WriteLine("Оберіть групу:");
            var group = MenuHelper.SelectFromList(_state.Groups, g => $"{g.Name} (Курс {g.CourseYear})", "Вибір: ");
            if (group == null) { MenuHelper.Pause(); return; }
            discipline.CheckAdmissionAndTakeExam(group);
            MenuHelper.Pause();
        }

        private void GiveCredit(Discipline discipline)
        {
            MenuHelper.PrintHeader($"ЗАЛІК — {discipline.Name}");
            Console.WriteLine("Оберіть групу:");
            var group = MenuHelper.SelectFromList(_state.Groups, g => $"{g.Name} (Курс {g.CourseYear})", "Вибір: ");
            if (group == null) { MenuHelper.Pause(); return; }
            discipline.GiveAutoCredit(group);
            MenuHelper.Pause();
        }

        private void RegisterGroup()
        {
            MenuHelper.PrintHeader("ЗАРЕЄСТРУВАТИ ГРУПУ НА ДИСЦИПЛІНУ");

            Console.WriteLine("Оберіть групу:");
            var group = MenuHelper.SelectFromList(_state.Groups, g => $"{g.Name} (Курс {g.CourseYear}, {g.TotalStudents} студ.)", "Вибір: ");
            if (group == null) { MenuHelper.Pause(); return; }

            Console.WriteLine("\nОберіть дисципліну:");
            var discipline = MenuHelper.SelectFromList(_state.Disciplines, d => d.Name, "Вибір: ");
            if (discipline == null) { MenuHelper.Pause(); return; }

            var equipment = SelectEquipment();
            _state.Manager.RegisterGroupForDiscipline(group, discipline, equipment);
            MenuHelper.Pause();
        }

        private List<IEquipment> SelectEquipment()
        {
            if (_state.Equipment.Count == 0)
            {
                MenuHelper.PrintInfo("Обладнання не додане. Використовуємо порожній набір.");
                return new List<IEquipment>();
            }

            Console.WriteLine("\nДоступне обладнання (оберіть яке використовуватиметься):");
            for (int i = 0; i < _state.Equipment.Count; i++)
                Console.WriteLine($"  {i + 1}. {_state.Equipment[i].Name} ({_state.Equipment[i].Type})");
            Console.WriteLine("  Введіть номери через кому (напр. 1,2) або Enter для всього:");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return new List<IEquipment>(_state.Equipment);

            var result = new List<IEquipment>();
            foreach (var part in input.Split(','))
            {
                if (int.TryParse(part.Trim(), out int idx) && idx >= 1 && idx <= _state.Equipment.Count)
                    result.Add(_state.Equipment[idx - 1]);
            }
            return result;
        }
    }
}
