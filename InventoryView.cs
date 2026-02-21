using System;
using InventoryManagement.Services;

namespace InventoryManagement.Views
{
    public class InventoryView
    {
        private InventoryService inventoryService;

        public InventoryView()
        {
            inventoryService = new InventoryService();
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== Inventory Management System ===");
                Console.WriteLine("1. View Inventory");
                Console.WriteLine("2. Update Stock");
                Console.WriteLine("3. Reset Inventory");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayInventory();
                        break;

                    case "2":
                        UpdateStock();
                        break;

                    case "3":
                        inventoryService.ResetInventory();
                        Console.WriteLine("Inventory has been reset.");
                        break;

                    case "4":
                        isRunning = false;
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void DisplayInventory()
        {
            string[,] products = inventoryService.GetProducts();

            Console.WriteLine("\nCurrent Inventory:");

            for (int i = 0; i < products.GetLength(1); i++)
            {
                Console.WriteLine($"{i + 1}. {products[0, i]} - Stock: {products[1, i]}");
            }
        }

        private void UpdateStock()
        {
            DisplayInventory();

            Console.Write("Select product number to update: ");
            int productNumber;

            if (int.TryParse(Console.ReadLine(), out productNumber))
            {
                int index = productNumber - 1;

                string[,] products = inventoryService.GetProducts();

                if (index >= 0 && index < products.GetLength(1))
                {
                    Console.Write("Enter new stock quantity: ");
                    string newStock = Console.ReadLine();

                    inventoryService.UpdateStock(index, newStock);
                    Console.WriteLine("Stock updated successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid product number.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}
