using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class ArchitectureDiscipline : Discipline
    {
        public ArchitectureDiscipline() : base("Software Architecture")
        {
            AllowedCourses.Add(2); 

            RequiredEquipment.Add(EquipmentType.PC); 

            Activities.AddRange(new[]
            {
                ActivityType.Lecture,
                ActivityType.LabWork,
                ActivityType.CourseWork,
                ActivityType.ModularTest,
                ActivityType.Exam
            });
        }

        protected override bool HasCompletedRequiredActivities(StudentGroup group)
        {
           
            return group.HasCompletedActivity(this.Name, ActivityType.LabWork) &&
                   group.HasCompletedActivity(this.Name, ActivityType.CourseWork);
        }
    }
}
