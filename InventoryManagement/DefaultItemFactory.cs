using InventoryManagement;

namespace InventoryManagement
{
    public class DefaultItemFactory : IItemFactory
    {
        public Weapon CreateWeapon()
        {
            return new WeaponBuilder()
                .SetName("Импульсный разрядник Mk-I")
                .SetDamage(25)
                .SetInfo("Лёгкое оружие ближнего боя для стандартных операций")
                .Build();
        }

        public Armour CreateArmour()
        {
            return new ArmourBuilder()
                .SetName("Тактический бронежилет класса A")
                .SetProtection(15)
                .SetInfo("Стандартная броня с базовым уровнем защиты")
                .Build();
        }

        public Elixir CreateElixir()
        {
            return new ElixirBuilder()
                .SetName("Стимулятор адреналина")
                .SetEffect("Временно повышает боевые характеристики на 30 единиц")
                .SetInfo("Базовый стимулятор для кратковременного усиления")
                .Build();
        }
    }
}
