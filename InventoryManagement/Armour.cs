using InventoryManagement;
namespace InventoryManagement;

public class Armour : Item, IEquipable, IUsable
{
    public int Protection { get; set; }

    public Armour(string name, int protection, string info)
        : base(name, info)
    {
        Protection = protection;
    }

    public void Wear()
    {
        Console.WriteLine($"Щитовой модуль {Name} активирован. Уровень защиты: {Protection} единиц.");
    }

    public void Use()
    {
        Console.WriteLine($"{Name} формирует защитный барьер мощностью {Protection} очков.");
    }

    public override void Activate()
    {
        Use();
    }
}
