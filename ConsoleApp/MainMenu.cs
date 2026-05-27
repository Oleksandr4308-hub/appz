using System;
using ConsoleApp.Menu;

namespace ConsoleApp
{
    public class MainMenu
    {
        private readonly AppState _state;
        private readonly GroupMenu _groupMenu;
        private readonly TeacherMenu _teacherMenu;
        private readonly DisciplineMenu _disciplineMenu;
        private readonly EquipmentMenu _equipmentMenu;

        public MainMenu(AppState state)
        {
            _state = state;
            _groupMenu = new GroupMenu(state);
            _teacherMenu = new TeacherMenu(state);
            _disciplineMenu = new DisciplineMenu(state);
            _equipmentMenu = new EquipmentMenu(state);
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                MenuHelper.PrintHeader("УНІВЕРСИТЕТСЬКІ ДИСЦИПЛІНИ — ВАРІАНТ 4");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"  Груп: {_state.Groups.Count}  |  Викладачів: {_state.Teachers.Count}  |  Обладнання: {_state.Equipment.Count}");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1.  Управління групами студентів");
                Console.WriteLine("  2.  Управління викладачами");
                Console.WriteLine("  3.  Проводити заняття з дисципліни");
                Console.WriteLine("  4.   Управління обладнанням");
                Console.WriteLine("  5.  Швидка демонстрація (авто-сценарій)");
                Console.WriteLine("  0.  Вийти");
                Console.Write("\nОберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1": _groupMenu.Show(); break;
                    case "2": _teacherMenu.Show(); break;
                    case "3": _disciplineMenu.Show(); break;
                    case "4": _equipmentMenu.Show(); break;
                    case "5": QuickDemo(); break;
                    case "0": running = false; break;
                    default:
                        MenuHelper.PrintError("Невірний вибір.");
                        MenuHelper.Pause();
                        break;
                }
            }

            Console.Clear();
            MenuHelper.PrintSuccess("До побачення!");
        }

        private void QuickDemo()
        {
            MenuHelper.PrintHeader("ШВИДКА ДЕМОНСТРАЦІЯ");
            MenuHelper.PrintInfo("Автоматично створюємо групи, викладачів, обладнання та проводимо сценарій...\n");

           
            var g1 = new Domain.Entities.StudentGroup("IPZ-21", 1, 25);
            var g2 = new Domain.Entities.StudentGroup("IPZ-20", 2, 22);
            var g3 = new Domain.Entities.StudentGroup("IPZ-19", 3, 20);
            var gSmall = new Domain.Entities.StudentGroup("IPZ-Мала", 1, 5);

            if (!_state.Groups.Exists(g => g.Name == "IPZ-21")) _state.Groups.Add(g1);
            if (!_state.Groups.Exists(g => g.Name == "IPZ-20")) _state.Groups.Add(g2);
            if (!_state.Groups.Exists(g => g.Name == "IPZ-19")) _state.Groups.Add(g3);
            if (!_state.Groups.Exists(g => g.Name == "IPZ-Мала")) _state.Groups.Add(gSmall);

            var t1 = new Domain.Entities.Teacher("Д-р Смит");
            var t2 = new Domain.Entities.Teacher("Проф. Іваненко");
            if (!_state.Teachers.Exists(t => t.Name == "Д-р Смит")) _state.Teachers.Add(t1);
            if (!_state.Teachers.Exists(t => t.Name == "Проф. Іваненко")) _state.Teachers.Add(t2);

            var pc = new Domain.Entities.Equipment(Domain.Enums.EquipmentType.PC, "Лаб. ПК");
            var audio = new Domain.Entities.Equipment(Domain.Enums.EquipmentType.Audio, "Навушники");
            var pcAndAudio = new System.Collections.Generic.List<Domain.Interfaces.IEquipment> { pc, audio };
            var pcOnly = new System.Collections.Generic.List<Domain.Interfaces.IEquipment> { pc };

            if (!_state.Equipment.Exists(e => e.Name == "Лаб. ПК")) _state.Equipment.Add(pc);
            if (!_state.Equipment.Exists(e => e.Name == "Навушники")) _state.Equipment.Add(audio);

            var oop = _state.Disciplines.Find(d => d.Name == "OOP") as Domain.Entities.OopDiscipline ?? new Domain.Entities.OopDiscipline();
            var arch = _state.Disciplines.Find(d => d.Name == "Software Architecture") as Domain.Entities.ArchitectureDiscipline ?? new Domain.Entities.ArchitectureDiscipline();
            var eng = _state.Disciplines.Find(d => d.Name == "English") as Domain.Entities.EnglishDiscipline ?? new Domain.Entities.EnglishDiscipline();

            oop.OnActivityCompleted += (_, msg) => MenuHelper.PrintSuccess(msg);
            oop.OnError += (_, msg) => MenuHelper.PrintError(msg);
            arch.OnActivityCompleted += (_, msg) => MenuHelper.PrintSuccess(msg);
            arch.OnError += (_, msg) => MenuHelper.PrintError(msg);
            eng.OnActivityCompleted += (_, msg) => MenuHelper.PrintSuccess(msg);
            eng.OnError += (_, msg) => MenuHelper.PrintError(msg);

            if (!_state.Disciplines.Contains(oop)) _state.Disciplines.Add(oop);
            if (!_state.Disciplines.Contains(arch)) _state.Disciplines.Add(arch);
            if (!_state.Disciplines.Contains(eng)) _state.Disciplines.Add(eng);

            Console.WriteLine("\n--- 1. Призначення викладачів ---");
            _state.Manager.AssignTeacherToDiscipline(t1, oop);
            _state.Manager.AssignTeacherToDiscipline(t1, arch); 

            Console.WriteLine("\n--- 2. Перевірка курсових обмежень ---");
            _state.Manager.RegisterGroupForDiscipline(g3, oop, pcOnly);  
            _state.Manager.RegisterGroupForDiscipline(g1, oop, pcOnly);  

            Console.WriteLine("\n--- 3. Перевірка обладнання ---");
            _state.Manager.RegisterGroupForDiscipline(g1, eng, pcOnly);     
            _state.Manager.RegisterGroupForDiscipline(g1, eng, pcAndAudio); 

            Console.WriteLine("\n--- 4. Підгрупи < 10 студентів ---");
            oop.ConductActivity(Domain.Enums.ActivityType.LabWork, gSmall, pcOnly); 

            Console.WriteLine("\n--- 5. Семестр ООП (IPZ-21) ---");
            oop.CheckAdmissionAndTakeExam(g1); 
            oop.ConductActivity(Domain.Enums.ActivityType.Lecture, g1, pcOnly);
            oop.ConductActivity(Domain.Enums.ActivityType.LabWork, g1, pcOnly);
            oop.ConductActivity(Domain.Enums.ActivityType.CourseWork, g1, pcOnly);
            oop.TakeModularTest(g1);
            oop.CheckAdmissionAndTakeExam(g1);
            oop.GiveAutoCredit(g1);

            Console.WriteLine("\n--- 6. Семестр Англійської (IPZ-20) ---");
            eng.ConductActivity(Domain.Enums.ActivityType.Practical, g2, pcAndAudio);
            eng.ConductActivity(Domain.Enums.ActivityType.Reading, g2, pcAndAudio);
            eng.ConductActivity(Domain.Enums.ActivityType.WritingTest, g2, pcAndAudio);
            eng.CheckAdmissionAndTakeExam(g2); 
            eng.ConductActivity(Domain.Enums.ActivityType.Speaking, g2, pcAndAudio);
            eng.CheckAdmissionAndTakeExam(g2);
            eng.GiveAutoCredit(g2);

            Console.WriteLine();
            MenuHelper.PrintSuccess("Демонстрацію завершено! Всі дані збережені, ви можете продовжити у меню.");
            MenuHelper.Pause();
        }
    }
}
