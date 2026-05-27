using Domain.Interfaces;

namespace Domain.Entities
{
    public class Teacher
    {
        public string Name { get; private set; }
        public Discipline? CurrentDiscipline { get; private set; }

        public Teacher(string name)
        {
            Name = name;
        }

        public bool StartTeaching(Discipline discipline)
        {
            if (CurrentDiscipline != null && CurrentDiscipline != discipline)
            {
               
                return false;
            }

            CurrentDiscipline = discipline;
            return true;
        }

        public void StopTeaching()
        {
            CurrentDiscipline = null!;
        }
    }
}
