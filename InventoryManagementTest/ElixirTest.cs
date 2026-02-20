using Xunit;
using InventoryManagement;

namespace InventoryManagementTest
{
    public class ElixirTest
    {
        [Fact]
        public void Elixir_Effect_Test()
        {
            var stim = new Elixir("Стимулятор", "Тест", "Сила +10");

            Assert.Equal("Сила +10", stim.Effect);
        }

        [Fact]
        public void Elixir_Activate_Test()
        {
            var stim = new Elixir("Стимулятор", "Тест", "Сила +10");

            stim.Activate();
        }
    }
}
