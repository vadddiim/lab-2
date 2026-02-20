using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class ArmourTest
    {
        [Fact]
        public void Armour_Protection_Test()
        {
            var shield = new Armour("Щит", 15, "Тест");

            Assert.Equal(15, shield.Protection);
        }

        [Fact]
        public void Armour_Activate_Test()
        {
            var shield = new Armour("Щит", 10, "Тест");

            shield.Activate();
        }
    }
}
