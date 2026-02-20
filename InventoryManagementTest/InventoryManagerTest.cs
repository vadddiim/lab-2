using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class InventoryManagerTests
    {
        [Fact]
        public void AddWeapon_Test()
        {
            var supplier = new DefaultItemFactory();
            var loader = new InventoryManager(supplier);
            var depot = new Inventory();

            loader.AddWeaponToInventory(depot);

            Assert.NotNull(depot);
        }

        [Fact]
        public void AddArmour_Test()
        {
            var supplier = new DefaultItemFactory();
            var loader = new InventoryManager(supplier);
            var depot = new Inventory();

            loader.AddArmourToInventory(depot);

            Assert.NotNull(depot);
        }

        [Fact]
        public void AddElixir_Test()
        {
            var supplier = new DefaultItemFactory();
            var loader = new InventoryManager(supplier);
            var depot = new Inventory();

            loader.AddElixirToInventory(depot);

            Assert.NotNull(depot);
        }
    }
}
