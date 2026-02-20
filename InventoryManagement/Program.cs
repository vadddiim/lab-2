using InventoryManagement;

class Program
{
    static void Main()
    {
        var bay = new Inventory();

        var supplier = new DefaultItemFactory();
        var loader = new InventoryManager(supplier);

        Console.WriteLine("Загрузка снаряжения в ангар станции...");

        loader.AddWeaponToInventory(bay);
        loader.AddArmourToInventory(bay);
        loader.AddElixirToInventory(bay);

        Console.WriteLine("Отсек оборудования содержит:");
        bay.ShowInventory();

        Console.WriteLine("Тест боевого модуля:");
        bay.UseItem("Импульсный разрядник Mk-I");

        Console.WriteLine("Система готова к развёртыванию.");
    }
}
