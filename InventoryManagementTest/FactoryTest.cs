using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class FactoryTest
    {
        [Fact]
        public void DefaultFactory_Test()
        {
            var supplier = new DefaultItemFactory();

            var gun = supplier.CreateWeapon();
            var shield = supplier.CreateArmour();
            var stim = supplier.CreateElixir();

            Assert.NotNull(gun);
            Assert.NotNull(shield);
            Assert.NotNull(stim);
        }

        [Fact]
        public void EpicFactory_Test()
        {
            var supplier = new EpicItemFactory();

            var gun = supplier.CreateWeapon();

            Assert.True(gun.Damage > 0);
        }
    }
}
