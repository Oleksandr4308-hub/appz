using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class UniversityManager
    {
        public bool AssignTeacherToDiscipline(Teacher teacher, Discipline discipline)
        {
            bool success = teacher.StartTeaching(discipline);
            if (!success)
            {
                Console.WriteLine($"[Manager] Error: Teacher {teacher.Name} is already teaching another discipline and cannot teach {discipline.Name} simultaneously.");
            }
            else
            {
                Console.WriteLine($"[Manager] Teacher {teacher.Name} has been assigned to teach {discipline.Name}.");
            }
            return success;
        }

        public void RegisterGroupForDiscipline(StudentGroup group, Discipline discipline, List<Interfaces.IEquipment> equipment)
        {
            Console.WriteLine($"\n[Manager] Attempting to register Group {group.Name} (Course {group.CourseYear}) for {discipline.Name}...");
            
            if (!discipline.IsCourseAllowed(group.CourseYear))
            {
                Console.WriteLine($"[Manager] Failed: Group {group.Name} is on course {group.CourseYear}, which is not allowed for {discipline.Name}.");
                return;
            }

            if (!discipline.HasRequiredEquipment(equipment))
            {
                Console.WriteLine($"[Manager] Failed: Group {group.Name} lacks the required equipment for {discipline.Name}.");
                return;
            }

            Console.WriteLine($"[Manager] Group {group.Name} successfully registered for {discipline.Name}.");
        }
    }
}
