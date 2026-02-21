using System;
using InventorySystem.Services;

namespace InventorySystem.Views
{
    public class InventoryView
    {
        private InventoryService _inventoryService;

        public InventoryView()
        {
            _inventoryService = new InventoryService();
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
                        ViewInventory();
                        break;
                    case "2":
                        UpdateStock();
                        break;
                    case "3":
                        ResetInventory();
                        break;
                    case "4":
                        isRunning = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private void ViewInventory()
        {
            Console.WriteLine("\n--- Current Inventory ---");
            string[,] inventory = _inventoryService.GetInventory();
            int productCount = _inventoryService.GetProductCount();

            for (int i = 0; i < productCount; i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[0, i]} - Stock: {inventory[1, i]}");
            }
            Console.WriteLine("-------------------------");
        }

        private void UpdateStock()
        {
            ViewInventory();
            Console.Write("Select the product number to update (1, 2, or 3): ");
            
            if (int.TryParse(Console.ReadLine(), out int productNumber))
            {
                int index = productNumber - 1;

                if (index >= 0 && index < _inventoryService.GetProductCount())
                {
                    Console.Write("Enter new stock quantity: ");
                    string newStock = Console.ReadLine();

                    if (_inventoryService.UpdateStock(index, newStock))
                    {
                        Console.WriteLine("Stock updated successfully.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid product number. Please select a valid item.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }

        private void ResetInventory()
        {
            _inventoryService.ResetInventory();
            Console.WriteLine("\nInventory has been reset to initial values.");
        }
    }
}
