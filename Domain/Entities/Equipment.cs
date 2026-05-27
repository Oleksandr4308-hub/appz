using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities
{
    public class Equipment : IEquipment
    {
        public EquipmentType Type { get; private set; }
        public string Name { get; private set; }

        public Equipment(EquipmentType type, string name)
        {
            Type = type;
            Name = name;
        }
    }
}
