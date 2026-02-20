namespace InventoryManagement
{
    public class InventoryManager
    {
        private readonly IItemFactory supplier;

        public InventoryManager(IItemFactory factory)
        {
            supplier = factory;
        }

        public void AddWeaponToInventory(Inventory bay)
        {
            Weapon blaster = supplier.CreateWeapon();
            bay.AddItem(blaster);
        }

        public void AddArmourToInventory(Inventory bay)
        {
            Armour shieldUnit = supplier.CreateArmour();
            bay.AddItem(shieldUnit);
        }

        public void AddElixirToInventory(Inventory bay)
        {
            Elixir stimpack = supplier.CreateElixir();
            bay.AddItem(stimpack);
        }
    }
}

