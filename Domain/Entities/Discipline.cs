using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities
{
    public abstract class Discipline
    {
        public string Name { get; protected set; }
        public List<int> AllowedCourses { get; protected set; }
        public List<EquipmentType> RequiredEquipment { get; protected set; }
        public List<ActivityType> Activities { get; protected set; }

        public event EventHandler<string>? OnActivityCompleted;
        public event EventHandler<string>? OnError;

        protected Discipline(string name)
        {
            Name = name;
            AllowedCourses = new List<int>();
            RequiredEquipment = new List<EquipmentType> { EquipmentType.PC }; // Mandatory by default
            Activities = new List<ActivityType>();
        }

        public bool HasRequiredEquipment(List<IEquipment> availableEquipment)
        {
            var availableTypes = availableEquipment.Select(e => e.Type).ToList();
            return RequiredEquipment.All(req => availableTypes.Contains(req));
        }

        public bool IsCourseAllowed(int courseYear)
        {
            return AllowedCourses.Contains(courseYear);
        }

        public virtual void ConductActivity(ActivityType activity, StudentGroup group, List<IEquipment> equipment)
        {
            if (!Activities.Contains(activity))
            {
                NotifyError($"Activity {activity} is not available in discipline {Name}.");
                return;
            }

            if (!IsCourseAllowed(group.CourseYear))
            {
                NotifyError($"Group {group.Name} (Course {group.CourseYear}) is not allowed to study {Name}.");
                return;
            }

            if (!HasRequiredEquipment(equipment))
            {
                NotifyError($"Missing required equipment for {Name}. Required: {string.Join(", ", RequiredEquipment)}");
                return;
            }

            if (activity == ActivityType.LabWork && !group.HasValidSubgroups())
            {
                NotifyError($"Group {group.Name} does not have valid subgroups for {activity}. Subgroup must be >= 10 students.");
                return;
            }

            group.CompleteActivity(this.Name, activity);
            NotifySuccess($"Group {group.Name} successfully completed {activity} in {Name}.");
        }

        public virtual void CheckAdmissionAndTakeExam(StudentGroup group)
        {
            if (HasCompletedRequiredActivities(group))
            {
                group.CompleteActivity(this.Name, ActivityType.Exam);
                NotifySuccess($"Group {group.Name} was admitted and passed the Exam for {Name}.");
            }
            else
            {
                NotifyError($"Group {group.Name} is not admitted to the Exam for {Name} due to incomplete coursework.");
            }
        }
        
        public virtual void TakeModularTest(StudentGroup group)
        {
            if (HasCompletedRequiredActivities(group))
            {
                group.CompleteActivity(this.Name, ActivityType.ModularTest);
                NotifySuccess($"Group {group.Name} was admitted and passed the Modular Test for {Name}.");
            }
            else
            {
                NotifyError($"Group {group.Name} is not admitted to the Modular Test for {Name}.");
            }
        }

        public virtual void GiveAutoCredit(StudentGroup group)
        {
            if (!Activities.Contains(ActivityType.Credit))
            {
                NotifyError($"Credit is not available for {Name}.");
                return;
            }

            group.CompleteActivity(this.Name, ActivityType.Credit);
            NotifySuccess($"Group {group.Name} received automatic Credit for {Name}.");
        }

        protected abstract bool HasCompletedRequiredActivities(StudentGroup group);

        protected void NotifySuccess(string message)
        {
            OnActivityCompleted?.Invoke(this, message);
        }

        protected void NotifyError(string message)
        {
            OnError?.Invoke(this, message);
        }
    }
}
