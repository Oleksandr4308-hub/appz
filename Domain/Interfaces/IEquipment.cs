using Domain.Enums;

namespace Domain.Interfaces
{
    public interface IEquipment
    {
        EquipmentType Type { get; }
        string Name { get; }
    }
}
