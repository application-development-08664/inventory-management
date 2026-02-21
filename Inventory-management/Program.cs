using System;

namespace InventoryManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            // Only create and run InventoryView
            InventoryView view = new InventoryView();
            view.Run();
        }
    }
}
