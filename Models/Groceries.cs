namespace InventoryMS.Models;

public class Groceries : Product
{
    public DateTime ExpirationDate { get; set; }

    public Groceries(string name, double price, int quantity, string category, SupplierInfo supplier, DateTime expirationDate)
        : base(name, price, quantity, category, supplier)
    {
        ExpirationDate = expirationDate;
        Type = "Groceries";
    }

    public override string GetProductType()
    {
        return "Groceries";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Expires on: {ExpirationDate.ToShortDateString()}");
        Console.WriteLine("----------------------------");
    }
}