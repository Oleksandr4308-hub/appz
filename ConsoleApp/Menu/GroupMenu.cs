using System;
using Domain.Entities;

namespace ConsoleApp.Menu
{
    public class GroupMenu
    {
        private readonly AppState _state;

        public GroupMenu(AppState state) { _state = state; }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                MenuHelper.PrintHeader("УПРАВЛІННЯ ГРУПАМИ СТУДЕНТІВ");
                Console.WriteLine("  1. Додати нову групу");
                Console.WriteLine("  2. Переглянути всі групи");
                Console.WriteLine("  0. Назад");
                Console.Write("\nОберіть: ");

                switch (Console.ReadLine())
                {
                    case "1": AddGroup(); break;
                    case "2": ViewGroups(); break;
                    case "0": back = true; break;
                    default: MenuHelper.PrintError("Невірний вибір."); MenuHelper.Pause(); break;
                }
            }
        }

        private void AddGroup()
        {
            MenuHelper.PrintHeader("ДОДАТИ ГРУПУ");
            string name = MenuHelper.ReadNonEmpty("Назва групи (напр. IPZ-21): ");
            int course = MenuHelper.ReadInt("Курс (1-4): ", 1, 4);
            int students = MenuHelper.ReadInt("Кількість студентів: ", 1, 200);

            _state.Groups.Add(new StudentGroup(name, course, students));
            MenuHelper.PrintSuccess($"Група '{name}' (Курс {course}, {students} студ.) успішно додана.");
            MenuHelper.Pause();
        }

        private void ViewGroups()
        {
            MenuHelper.PrintHeader("СПИСОК ГРУП");
            if (_state.Groups.Count == 0)
            {
                MenuHelper.PrintInfo("Груп немає. Спочатку додайте групу.");
            }
            else
            {
                Console.WriteLine($"  {"Назва",-15} {"Курс",-8} {"Студентів",-12}");
                Console.WriteLine(new string('-', 40));
                foreach (var g in _state.Groups)
                    Console.WriteLine($"  {g.Name,-15} {g.CourseYear,-8} {g.TotalStudents,-12}");
            }
            MenuHelper.Pause();
        }
    }
}
