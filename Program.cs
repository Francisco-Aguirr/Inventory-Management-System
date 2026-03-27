﻿using System.Diagnostics;
using InventoryMS.Models;
using InventoryMS.Services;
using System.Globalization;

namespace InventoryMS;

class Program
{
    static void Main(string[] args)
    {
        InventoryManager manager = new InventoryManager();
        manager.LoadFromFile();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==== INVENTORY SYSTEM ====");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Search by Name");
            Console.WriteLine("4. Search by Category");
            Console.WriteLine("5. Update Product");
            Console.WriteLine("6. Remove Product");
            Console.WriteLine("7. Show Total Value");
            Console.WriteLine("8. Save inventory");
            Console.WriteLine("0. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddProductMenu(manager);
                    break;

                case "2":
                    manager.DisplayProducts();
                    break;

                case "3":
                    Console.Write("Enter name: ");
                    string nameSearch = Console.ReadLine() ?? "";
                    manager.SearchByName(nameSearch);
                    break;

                case "4":
                    Console.Write("Enter category: ");
                    string categorySearch = Console.ReadLine() ?? "";
                    manager.SearchByCategory(categorySearch);
                    break;

                case "5":
                    UpdateProductMenu(manager);
                    break;

                case "6":
                    Console.Write("Enter product name to remove: ");
                    string removeName = Console.ReadLine() ?? "";
                    manager.RemoveProduct(removeName);
                    break;

                case "7":
                    manager.ShowTotalValue();
                    break;

                case "8":
                    manager.SaveToFile();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void AddProductMenu(InventoryManager manager)
    {
        Console.WriteLine("\nSelect product type:");
        Console.WriteLine("1. Electronics");
        Console.WriteLine("2. Groceries");
        Console.Write("Choice: ");
        string typeChoice = Console.ReadLine() ?? "";

        string name = ReadNonEmptyString("Name: ");

        double price = ReadPositiveDouble("Price: ");
        int quantity = ReadPositiveInt("Quantity: ");

        string category = ReadNonEmptyString("Category: ");

        string supplierName = ReadNonEmptyString("Supplier Name: ");
        string supplierContact = ReadNonEmptyString("Supplier Contact: ");

        SupplierInfo supplier = new SupplierInfo(supplierName, supplierContact);

        if (typeChoice == "1")
        {
            int warranty = ReadPositiveInt("Warranty (months): ");

            Product product = new Electronics(name, price, quantity, category, supplier, warranty);
            manager.AddProduct(product);
        }
        else if (typeChoice == "2")
        {
            DateTime expiration = ReadFutureDate("Expiration date (yyyy-mm-dd): ");

            Product product = new Groceries(name, price, quantity, category, supplier, expiration);
            manager.AddProduct(product);
        }
        else
        {
            Console.WriteLine("Invalid product type.");
        }
    }

    static void UpdateProductMenu(InventoryManager manager)
    {
        Console.Write("Enter product name to update: ");
        string name = Console.ReadLine() ?? "";
        
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Product name cannot be empty.");
            return;
        }

        double price = ReadNonNegativeDouble("New price: ");
        int quantity = ReadNonNegativeInt("New quantity: ");

        manager.UpdateProduct(name, price, quantity);
    }
    
    static string ReadNonEmptyString(string message)
    {
        string value;
        while (true)
        {
            Console.Write(message);
            value = Console.ReadLine() ?? "";
            
            if (!string.IsNullOrWhiteSpace(value))
                return value;
            
            Console.WriteLine("Value cannot be empty. Please enter a valid value.");
        }
    }

    static int ReadPositiveInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                if (value > 0)
                    return value;
                Console.WriteLine("Value must be greater than 0. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }
    
    static int ReadNonNegativeInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                if (value >= 0)
                    return value;
                Console.WriteLine("Value cannot be negative. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }

    static double ReadPositiveDouble(string message)
    {
        double value;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                if (value > 0)
                    return value;
                Console.WriteLine("Value must be greater than 0. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }
    
    static double ReadNonNegativeDouble(string message)
    {
        double value;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                if (value >= 0)
                    return value;
                Console.WriteLine("Value cannot be negative. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }

    static DateTime ReadDate(string message)
    {
        DateTime value;
        while (true)
        {
            Console.Write(message);
            if (DateTime.TryParse(Console.ReadLine(), out value))
                return value;

            Console.WriteLine("Invalid date. Use format yyyy-mm-dd.");
        }
    }
    
    static DateTime ReadFutureDate(string message)
    {
        DateTime value;
        while (true)
        {
            Console.Write(message);
            if (DateTime.TryParse(Console.ReadLine(), out value))
            {
                if (value.Date >= DateTime.Now.Date)
                    return value;
                Console.WriteLine("Expiration date must be today or in the future. Try again.");
            }
            else
            {
                Console.WriteLine("Invalid date. Use format yyyy-mm-dd.");
            }
        }
    }
}