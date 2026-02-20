using InventoryManagement;

namespace InventoryManagement
{
    public class ArmourBuilder
    {
        private string name = "Неизвестный щитовой модуль";
        private int protection = 0;
        private string info = "Описание отсутствует";

        public ArmourBuilder SetName(string name)
        {
            this.name = name;
            return this;
        }

        public ArmourBuilder SetProtection(int protection)
        {
            this.protection = protection;
            return this;
        }

        public ArmourBuilder SetInfo(string info)
        {
            this.info = info;
            return this;
        }

        public Armour Build()
        {
            return new Armour(name, protection, info)
            {
                Name = name,
                Info = info
            };
        }
    }
}
