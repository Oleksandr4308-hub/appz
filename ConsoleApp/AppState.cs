using System.Collections.Generic;
using Domain.Entities;
using Domain.Interfaces;

namespace ConsoleApp
{
    public class AppState
    {
        public List<StudentGroup> Groups { get; } = new();
        public List<Teacher> Teachers { get; } = new();
        public List<IEquipment> Equipment { get; } = new();
        public List<Discipline> Disciplines { get; } = new();
        public UniversityManager Manager { get; } = new();
    }
}
