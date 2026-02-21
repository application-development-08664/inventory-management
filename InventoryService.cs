namespace InventorySystem.Services
{
    public class InventoryService
    {
        private string[,] products;
        private string[] initialStock;

        public InventoryService()
        {
            products = new string[2, 3] 
            {
                { "Apples", "Milk", "Bread" },
                { "6", "7", "15" }
            };

            initialStock = new string[3] { "6", "7", "15" };
        }

        public string[,] GetInventory()
        {
            return products;
        }

        public int GetProductCount()
        {
            return products.GetLength(1);
        }

        public bool UpdateStock(int index, string newStockQuantity)
        {
            if (index >= 0 && index < products.GetLength(1))
            {
                products[1, index] = newStockQuantity;
                return true;
            }
            return false;
        }

        public void ResetInventory()
        {
            for (int i = 0; i < products.GetLength(1); i++)
            {
                products[1, i] = initialStock[i];
            }
        }
    }
}
