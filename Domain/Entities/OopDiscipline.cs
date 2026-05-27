using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class OopDiscipline : Discipline
    {
        public OopDiscipline() : base("OOP")
        {
            AllowedCourses.Add(1); 

           
            RequiredEquipment.Add(EquipmentType.PC); 

            Activities.AddRange(new[]
            {
                ActivityType.Lecture,
                ActivityType.LabWork,
                ActivityType.CourseWork,
                ActivityType.ModularTest,
                ActivityType.Exam,
                ActivityType.Credit
            });
        }

        protected override bool HasCompletedRequiredActivities(StudentGroup group)
        {
            
            return group.HasCompletedActivity(this.Name, ActivityType.LabWork) &&
                   group.HasCompletedActivity(this.Name, ActivityType.CourseWork);
        }
    }
}
