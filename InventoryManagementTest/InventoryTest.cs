using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class InventoryTest
    {
        [Fact]
        public void AddItem_Test()
        {
            var depot = new Inventory();
            var blaster = new Weapon("Бластер", 10, "Тест");

            depot.AddItem(blaster);

            Assert.NotNull(depot.GetItem("Бластер"));
        }

        [Fact]
        public void UseItem_Test()
        {
            var depot = new Inventory();
            var stimpack = new Elixir("Стимулятор", "Тест", "Регенерация");

            depot.AddItem(stimpack);
            depot.UseItem("Стимулятор");

        }

        [Fact]
        public void Upgrade_Test()
        {
            var depot = new Inventory();
            var blaster = new Weapon("Бластер", 10, "Тест");

            depot.AddItem(blaster);
            depot.Upgrade("Бластер");

            Assert.True(blaster.Damage > 10);
        }
    }
}
