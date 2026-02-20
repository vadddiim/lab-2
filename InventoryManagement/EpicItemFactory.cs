namespace InventoryManagement
{
    public class EpicItemFactory : IItemFactory
    {
        public Weapon CreateWeapon()
        {
            return new WeaponBuilder()
                .SetName("Плазменная винтовка Nemesis")
                .SetDamage(90)
                .SetInfo("Высокоточное оружие для устранения тяжелобронированных целей")
                .Build();
        }

        public Armour CreateArmour()
        {
            return new ArmourBuilder()
                .SetName("Экзоскелет класса Titan")
                .SetProtection(70)
                .SetInfo("Усиленный экзоскелет с максимальной степенью защиты")
                .Build();
        }

        public Elixir CreateElixir()
        {
            return new ElixirBuilder()
                .SetName("Нанокапсула регенерации")
                .SetEffect("Активирует нанороботов для восстановления 280 единиц здоровья")
                .SetInfo("Экстренный медицинский модуль для полевого применения")
                .Build();
        }
    }
}

