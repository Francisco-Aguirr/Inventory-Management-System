namespace InventoryMS.Models;

public struct SupplierInfo
{
    public string Name { get; set; }
    public string Contact { get; set; }

    public SupplierInfo(string name, string contact)
    {
        Name = name;
        Contact = contact;
    }

}