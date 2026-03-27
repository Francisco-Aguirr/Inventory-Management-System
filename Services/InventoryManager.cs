using System.Linq;
using InventoryMS.Models;
using System.Text.Json;

namespace InventoryMS.Services;

public class InventoryManager
{
    private List<Product> products = new List<Product>();

    //Add Product
    public void AddProduct(Product product)
    {
        // Validate product data
        if (product == null)
        {
            Console.WriteLine("Invalid product data.");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            Console.WriteLine("Product name cannot be empty.");
            return;
        }
        
        if (product.Price < 0)
        {
            Console.WriteLine("Price cannot be negative.");
            return;
        }
        
        if (product.Quantity < 0)
        {
            Console.WriteLine("Quantity cannot be negative.");
            return;
        }
        
        // Check if product with same name already exists
        var existingProduct = products.FirstOrDefault(p => p.Name.ToLower() == product.Name.ToLower());
        if (existingProduct != null)
        {
            Console.WriteLine($"A product with name '{product.Name}' already exists.");
            Console.Write("Do you want to update the quantity instead? (y/n): ");
            string response = Console.ReadLine() ?? "";
            if (response.ToLower() == "y")
            {
                existingProduct.Quantity += product.Quantity;
                Console.WriteLine($"Quantity updated. New quantity: {existingProduct.Quantity}");
            }
            return;
        }
        
        products.Add(product);
        Console.WriteLine("Product added successfully!");
    }

    //Display all products
    public void DisplayProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("No products in inventory.");
            return;
        }

        Console.WriteLine($"\nTotal products: {products.Count}");
        foreach (var product in products)
        {
            product.DisplayInfo();
        }
    }

    //Search by name
    public void SearchByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Search term cannot be empty.");
            return;
        }
        
        var results = products
            .Where(p => p.Name.ToLower().Contains(name.ToLower()))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine($"No products found with name containing '{name}'.");
            return;
        }

        Console.WriteLine($"Found {results.Count} product(s):");
        foreach (var product in results)
        {
            product.DisplayInfo();
        }
    }

    //Search by category
    public void SearchByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Category cannot be empty.");
            return;
        }
        
        var results = products
            .Where(p => p.Category.ToLower() == category.ToLower())
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine($"No products found in category '{category}'.");
            return;
        }

        Console.WriteLine($"Found {results.Count} product(s) in category '{category}':");
        foreach (var product in results)
        {
            product.DisplayInfo();
        }
    }

    //Remove product
    public void RemoveProduct(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Product name cannot be empty.");
            return;
        }
        
        var product = products.FirstOrDefault(p => p.Name.ToLower() == name.ToLower());

        if (product == null)
        {
            Console.WriteLine($"Product '{name}' not found.");
            return;
        }

        Console.Write($"Are you sure you want to remove '{product.Name}'? (y/n): ");
        string confirmation = Console.ReadLine() ?? "";
        
        if (confirmation.ToLower() == "y")
        {
            products.Remove(product);
            Console.WriteLine("Product removed successfully.");
        }
        else
        {
            Console.WriteLine("Removal cancelled.");
        }
    }

    //Update product
    public void UpdateProduct(string name, double newPrice, int newQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Product name cannot be empty.");
            return;
        }
        
        var product = products.FirstOrDefault(p => p.Name.ToLower() == name.ToLower());

        if (product == null)
        {
            Console.WriteLine($"Product '{name}' not found.");
            return;
        }

        if (newPrice < 0)
        {
            Console.WriteLine("Price cannot be negative. Update cancelled.");
            return;
        }
        
        if (newQuantity < 0)
        {
            Console.WriteLine("Quantity cannot be negative. Update cancelled.");
            return;
        }

        product.Price = newPrice;
        product.Quantity = newQuantity;

        Console.WriteLine("Product updated successfully.");
    }

    //Total inventory value
    public double GetTotalValue()
    {
        return products.Sum(p => p.Price * p.Quantity);
    }

    public void ShowTotalValue()
    {
        double total = GetTotalValue();
        Console.WriteLine($"Total inventory value: €{total:F2}");
        Console.WriteLine($"Number of products: {products.Count}");
    }

    //method to save inventory to file
    public void SaveToFile()
    {
        try
        {
            string json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText("inventory.json", json);
            Console.WriteLine($"Inventory saved successfully! ({products.Count} products)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving inventory: {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists("inventory.json"))
            {
                Console.WriteLine("No saved inventory found. Starting with empty inventory.");
                return;
            }

            string json = File.ReadAllText("inventory.json");

            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("Inventory file is empty. Starting with empty inventory.");
                return;
            }

            var tempList = JsonSerializer.Deserialize<List<JsonElement>>(json) 
                   ?? new List<JsonElement>();

            products = new List<Product>();
            int loadedCount = 0;

            foreach (var item in tempList)
            {
                try
                {
                    string type = item.GetProperty("Type").GetString() ?? "";

                    if (type == "Electronics")
                    {
                        var product = JsonSerializer.Deserialize<Electronics>(item.GetRawText());
                        if (product != null)
                        {
                            products.Add(product);
                            loadedCount++;
                        }
                    }
                    else if (type == "Groceries")
                    {
                        var product = JsonSerializer.Deserialize<Groceries>(item.GetRawText());
                        if (product != null)
                        {
                            products.Add(product);
                            loadedCount++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading product: {ex.Message}");
                }
            }

            Console.WriteLine($"Inventory loaded successfully! ({loadedCount} products)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading inventory: {ex.Message}");
            products = new List<Product>();
        }
    }
}