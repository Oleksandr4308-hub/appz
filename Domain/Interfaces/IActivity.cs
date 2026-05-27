using Domain.Enums;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IActivity
    {
        ActivityType Type { get; }
        string Name { get; }
        bool RequiresSubgroups { get; }
        
        void Execute(StudentGroup group);
    }
}
