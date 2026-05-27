using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class StudentGroup
    {
        public string Name { get; private set; }
        public int CourseYear { get; private set; }
        public int TotalStudents { get; private set; }
        
       
        private Dictionary<string, List<ActivityType>> _completedActivities;

        public StudentGroup(string name, int courseYear, int totalStudents)
        {
            Name = name;
            CourseYear = courseYear;
            TotalStudents = totalStudents;
            _completedActivities = new Dictionary<string, List<ActivityType>>();
        }

        public bool HasValidSubgroups()
        {
            
            return TotalStudents >= 10;
        }

        public void CompleteActivity(string disciplineName, ActivityType activity)
        {
            if (!_completedActivities.ContainsKey(disciplineName))
            {
                _completedActivities[disciplineName] = new List<ActivityType>();
            }

            if (!_completedActivities[disciplineName].Contains(activity))
            {
                _completedActivities[disciplineName].Add(activity);
            }
        }

        public bool HasCompletedActivity(string disciplineName, ActivityType activity)
        {
            return _completedActivities.ContainsKey(disciplineName) && 
                   _completedActivities[disciplineName].Contains(activity);
        }
    }
}
