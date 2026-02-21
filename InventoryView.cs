using System;
using InventoryManagement.Services;

namespace InventoryManagement.Views
{
    public class InventoryView
    {
        private InventoryService service;

        public InventoryView()
        {
            service = new InventoryService();
        }

        public static void Main(string[] args)
        {
            InventoryView view = new InventoryView();
            view.Run();
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DisplayInventory();
                        break;

                    case "2":
                        UpdateStock();
                        break;

                    case "3":
                        service.ResetInventory();
                        Console.WriteLine("Inventory has been reset.\n");
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid option.\n");
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("=== INVENTORY MENU ===");
            Console.WriteLine("1. View Inventory");
            Console.WriteLine("2. Update Stock");
            Console.WriteLine("3. Reset Inventory");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
        }

        private void DisplayInventory()
        {
            string[,] products = service.GetInventory();

            for (int i = 0; i < service.GetProductCount(); i++)
            {
                Console.WriteLine($"{i+1}. {products[0,i]} - Stock: {products[1,i]}");
            }

            Console.WriteLine();
        }

        private void UpdateStock()
        {
            DisplayInventory();

            Console.Write("Enter product number: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Enter new stock: ");
            string newStock = Console.ReadLine();

            service.UpdateStock(index, newStock);

            Console.WriteLine("Stock updated.\n");
        }
    }
}
