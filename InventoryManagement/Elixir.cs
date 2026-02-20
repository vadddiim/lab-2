using InventoryManagement;

namespace InventoryManagement
{
    public class Elixir : Item, IUsable
    {
        public string Effect { get; set; }
        private bool isConsumed = false;

        public Elixir(string name, string info, string effect)
                : base(name, info)
        {
            Effect = effect;
        }

        public void DisplayInfo()
        {
            string status = isConsumed ? "[Использован]" : "[Запломбирован]";
            Console.WriteLine($"{Name}: {Info} {status}. Активный компонент: {Effect}");
        }

        public override void Activate()
        {
            if (isConsumed)
            {
                Console.WriteLine($"Стимулятор {Name} уже был применён ранее.");
                return;
            }

            isConsumed = true;
            Console.WriteLine($"Вы вводите стимулятор {Name}. {Effect}");
        }
    }
}
