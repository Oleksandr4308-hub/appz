using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class EnglishDiscipline : Discipline
    {
        public EnglishDiscipline() : base("English")
        {
            AllowedCourses.Add(1); 
            AllowedCourses.Add(2); 

            RequiredEquipment.Add(EquipmentType.PC); 
            RequiredEquipment.Add(EquipmentType.Audio); 

            Activities.AddRange(new[]
            {
                ActivityType.Practical,
                ActivityType.Reading,
                ActivityType.WritingTest,
                ActivityType.Speaking,
                ActivityType.ModularTest,
                ActivityType.Exam,
                ActivityType.Credit
            });
        }

        protected override bool HasCompletedRequiredActivities(StudentGroup group)
        {
      
            return group.HasCompletedActivity(this.Name, ActivityType.Practical) &&
                   group.HasCompletedActivity(this.Name, ActivityType.Reading) &&
                   group.HasCompletedActivity(this.Name, ActivityType.WritingTest) &&
                   group.HasCompletedActivity(this.Name, ActivityType.Speaking);
        }
    }
}
