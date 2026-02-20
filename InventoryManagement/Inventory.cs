namespace InventoryManagement
{
    public class Inventory
    {
        private readonly List<Item> modules = new List<Item>();

        public void AddItem(Item module)
        {
            modules.Add(module);
            Console.WriteLine($"Модуль «{module.Name}» загружен в отсек.");
        }

        public void UseItem(string label)
        {
            Item module = GetItem(label);

            if (module is IUsable usable)
            {
                usable.Activate();
                modules.Remove(module);
                Console.WriteLine($"Модуль «{module.Name}» отработал и деактивирован.");
            }
            else
            {
                Console.WriteLine($"Модуль «{module.Name}» не поддерживает активацию.");
            }
        }

        public void Upgrade(string label)
        {
            Item module = GetItem(label);

            if (module is IUpgrade upgradableModule)
            {
                upgradableModule.Upgrade();
            }
            else
            {
                Console.WriteLine($"Модуль «{module.Name}» не поддерживает модернизацию.");
            }
        }

        public Item GetItem(string label)
        {
            return modules.FirstOrDefault(m => m.Name == label)
                   ?? throw new InvalidOperationException("Модуль с таким идентификатором не найден.");
        }

        public void ShowInventory()
        {
            Console.WriteLine("Содержимое оборудования в отсеке:");
            foreach (Item module in modules)
            {
                Console.WriteLine($"• {module.Name} — {module.Info}");
            }
        }
    }
}

