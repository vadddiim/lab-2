using InventoryManagement;

namespace InventoryManagement
{
    public interface IItemFactory
    {
        Weapon CreateWeapon();
        Armour CreateArmour();
        Elixir CreateElixir();
    }
}
