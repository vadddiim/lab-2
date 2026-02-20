using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class WeaponTest
    {
        [Fact]
        public void Weapon_Damage_Test()
        {
            var gun = new Weapon("Бластер", 20, "Тест");

            Assert.Equal(20, gun.Damage);
        }

        [Fact]
        public void Weapon_Upgrade_Test()
        {
            var gun = new Weapon("Бластер", 10, "Тест");

            gun.Upgrade();

            Assert.Equal(30, gun.Damage);
        }

        [Fact]
        public void Weapon_Activate_Test()
        {
            var gun = new Weapon("Бластер", 5, "Тест");

            gun.Activate();
        }
    }
}
