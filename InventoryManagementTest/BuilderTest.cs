using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class BuilderTest
    {
        [Fact]
        public void WeaponBuilder_Test()
        {
            var gun = new WeaponBuilder()
                .SetName("Дробовик")
                .SetDamage(40)
                .Build();

            Assert.NotNull(gun);
            Assert.True(gun.Damage > 0);
        }

        [Fact]
        public void ArmourBuilder_Test()
        {
            var shield = new ArmourBuilder()
                .SetName("Визор")
                .SetProtection(25)
                .Build();

            Assert.NotNull(shield);
            Assert.True(shield.Protection > 0);
        }
    }
}
