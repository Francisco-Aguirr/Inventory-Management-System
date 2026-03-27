namespace InventoryMS.Models;

public class Electronics : Product
{
    public int WarrantyMonths { get; set; }

    public Electronics(string name, double price, int quantity, string category, SupplierInfo supplier, int warrantyMonths)
        : base(name, price, quantity, category, supplier)
    {
        WarrantyMonths = warrantyMonths;
        Type = "Electronics";
    }

    public override string GetProductType()
    {
        return "Electronics";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Warranty: {WarrantyMonths} months");
        Console.WriteLine("----------------------------");
    }
}