using System;
using Domain.Entities;

namespace ConsoleApp.Menu
{
    public class TeacherMenu
    {
        private readonly AppState _state;

        public TeacherMenu(AppState state) { _state = state; }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                MenuHelper.PrintHeader("УПРАВЛІННЯ ВИКЛАДАЧАМИ");
                Console.WriteLine("  1. Додати викладача");
                Console.WriteLine("  2. Переглянути всіх викладачів");
                Console.WriteLine("  3. Призначити викладача на дисципліну");
                Console.WriteLine("  4. Звільнити викладача від дисципліни");
                Console.WriteLine("  0. Назад");
                Console.Write("\nОберіть: ");

                switch (Console.ReadLine())
                {
                    case "1": AddTeacher(); break;
                    case "2": ViewTeachers(); break;
                    case "3": AssignTeacher(); break;
                    case "4": FreeTeacher(); break;
                    case "0": back = true; break;
                    default: MenuHelper.PrintError("Невірний вибір."); MenuHelper.Pause(); break;
                }
            }
        }

        private void AddTeacher()
        {
            MenuHelper.PrintHeader("ДОДАТИ ВИКЛАДАЧА");
            string name = MenuHelper.ReadNonEmpty("Ім'я викладача: ");
            _state.Teachers.Add(new Teacher(name));
            MenuHelper.PrintSuccess($"Викладач '{name}' успішно доданий.");
            MenuHelper.Pause();
        }

        private void ViewTeachers()
        {
            MenuHelper.PrintHeader("СПИСОК ВИКЛАДАЧІВ");
            if (_state.Teachers.Count == 0)
            {
                MenuHelper.PrintInfo("Викладачів немає.");
            }
            else
            {
                Console.WriteLine($"  {"Ім'я",-25} {"Поточна дисципліна",-25}");
                Console.WriteLine(new string('-', 52));
                foreach (var t in _state.Teachers)
                {
                    string disc = t.CurrentDiscipline?.Name ?? "—";
                    Console.WriteLine($"  {t.Name,-25} {disc,-25}");
                }
            }
            MenuHelper.Pause();
        }

        private void AssignTeacher()
        {
            MenuHelper.PrintHeader("ПРИЗНАЧИТИ ВИКЛАДАЧА НА ДИСЦИПЛІНУ");

            Console.WriteLine("Оберіть викладача:");
            var teacher = MenuHelper.SelectFromList(_state.Teachers, t => $"{t.Name} (зараз: {t.CurrentDiscipline?.Name ?? "вільний"})", "Вибір: ");
            if (teacher == null) { MenuHelper.Pause(); return; }

            Console.WriteLine("\nОберіть дисципліну:");
            var discipline = MenuHelper.SelectFromList(_state.Disciplines, d => d.Name, "Вибір: ");
            if (discipline == null) { MenuHelper.Pause(); return; }

            bool ok = _state.Manager.AssignTeacherToDiscipline(teacher, discipline);
            MenuHelper.Pause();
        }

        private void FreeTeacher()
        {
            MenuHelper.PrintHeader("ЗВІЛЬНИТИ ВИКЛАДАЧА ВІД ДИСЦИПЛІНИ");
            Console.WriteLine("Оберіть викладача:");
            var teacher = MenuHelper.SelectFromList(
                _state.Teachers,
                t => $"{t.Name} (зараз: {t.CurrentDiscipline?.Name ?? "вільний"})",
                "Вибір: "
            );
            if (teacher == null) { MenuHelper.Pause(); return; }

            if (teacher.CurrentDiscipline == null)
            {
                MenuHelper.PrintInfo($"Викладач '{teacher.Name}' вже вільний.");
            }
            else
            {
                string discName = teacher.CurrentDiscipline.Name;
                teacher.StopTeaching();
                MenuHelper.PrintSuccess($"Викладач '{teacher.Name}' звільнений від дисципліни '{discName}'.");
            }
            MenuHelper.Pause();
        }
    }
}
