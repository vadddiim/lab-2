using InventoryManagement;

namespace InventoryManagement
{
    public class Weapon : Item, IEquipable, IUsable, IUpgrade
    {
        public int Damage { get; set; }

        public Weapon(string name, int damage, string info) : base(name, info)
        {
            Damage = damage;
        }

        public void Wear()
        {
            Console.WriteLine($"{Name} активирован и заряжен.");
        }

        public void Use()
        {
            Console.WriteLine($"{Name} открывает огонь, нанося {Damage} единиц урона.");
        }

        public void Upgrade()
        {
            Damage += 20;
            Console.WriteLine($"{Name} модернизировано. Обновлённая мощность: {Damage}");
        }

        public override void Activate()
        {
            Use();
        }
    }
}
