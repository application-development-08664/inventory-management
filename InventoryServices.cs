using System;

namespace InventoryManagement.Services
{
    public class InventoryService
    {
        private string[,] products =
        {
            { "Apples", "Milk", "Bread" },
            { "10", "5", "20" }
        };

        private string[] initialStock;

        public InventoryService()
        {
            // Store original stock values
            initialStock = new string[products.GetLength(1)];

            for (int i = 0; i < products.GetLength(1); i++)
            {
                initialStock[i] = products[1, i];
            }
        }

        // Return the product array
        public string[,] GetProducts()
        {
            return products;
        }

        // Update stock of selected product
        public void UpdateStock(int productIndex, string newStock)
        {
            products[1, productIndex] = newStock;
        }

        // Reset stock to original values
        public void ResetInventory()
        {
            for (int i = 0; i < products.GetLength(1); i++)
            {
                products[1, i] = initialStock[i];
            }
        }
    }
}
