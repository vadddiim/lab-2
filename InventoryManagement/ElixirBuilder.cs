using InventoryManagement;

namespace InventoryManagement
{
    public class ElixirBuilder
    {
        private string name = "Неизвестный стимулятор";
        private string info = "Неидентифицированный контейнер с активным веществом";
        private string effect = "Характеристики не определены";

        public ElixirBuilder SetName(string name)
        {
            this.name = name;
            return this;
        }

        public ElixirBuilder SetInfo(string info)
        {
            this.info = info;
            return this;
        }

        public ElixirBuilder SetEffect(string effect)
        {
            this.effect = effect;
            return this;
        }

        public Elixir Build()
        {
            return new Elixir(name, info, effect)
            {
                Name = name,
                Info = info
            };
        }
    }
}