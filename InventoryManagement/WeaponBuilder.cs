using InventoryManagement;

namespace InventoryManagement
{
    public class WeaponBuilder
    {
        private string name = "Неизвестный боевой модуль";
        private int damage = 0;
        private string info = "Описание отсутствует";

        public WeaponBuilder SetName(string name)
        {
            this.name = name;
            return this;
        }

        public WeaponBuilder SetDamage(int damage)
        {
            this.damage = damage;
            return this;
        }

        public WeaponBuilder SetInfo(string info)
        {
            this.info = info;
            return this;
        }

        public Weapon Build()
        {
            return new Weapon(name, damage, info)
            {
                Name = name,
                Info = info
            };
        }
    }
}
