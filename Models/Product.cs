namespace InventoryMS.Models;

public abstract class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public string Category { get; set; }
    public SupplierInfo Supplier { get; set; }
    public string Type { get; set; } = "";

    public Product(string name, double price, int quantity, string category, SupplierInfo supplier )
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        Category = category;
        Supplier = supplier;
    }

    //abstract method (abligatory on child classes)
    public abstract string GetProductType();

    //common method (polimorfism)
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Supplier: {Supplier.Name} - {Supplier.Contact}");
    }
}