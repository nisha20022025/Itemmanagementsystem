using System;
using System.Collections.Generic;
public class Item
{
    public int Id;
    public string Name;
    public string Description;
    public Item(int id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
    public int GetId()
    {
        return Id;
    }
    public void Display()
    {
        Console.WriteLine("Item id:" + Id);
        Console.WriteLine("Item name:" + Name);
        Console.WriteLine("Item Description:" + Description);
    }
}
public class ManagementApp
{
    List<Item> list = new List<Item>();
    static void Main(string[] args)
    {
        ManagementApp app = new ManagementApp();
        while (true)
        {
            Console.WriteLine("ITEM MANAGEMENT SYSTEM");
            Console.WriteLine("1.Add Item");
            Console.WriteLine("2.Get Item");
            Console.WriteLine("3.Remove Item");
            Console.WriteLine("4.GetAll Item");
            Console.WriteLine("5.Update Item");
            Console.WriteLine("6.Exit");
            Console.Write("Enter Your Choice:");
            int c = int.Parse(Console.ReadLine());
            switch (c)
            {
                case 1:
                    app.AddItem();
                    break;
                case 2:
                    app.GetItem();
                    break;
                case 3:
                    app.RemoveItem();
                    break;
                case 4:
                    app.GetAllItem();
                    break;
                case 5:
                    app.UpdateItem();
                    break;
                case 6:
                    Console.WriteLine("Thanks for visiting");
                    return;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
        }
    }
    public void AddItem()
    {
        Console.Write("Enter the Itemid: ");
        int id = int.Parse(Console.ReadLine());
        foreach (Item n in list)
        {
            if (n.Id == id)
            {
                Console.WriteLine("ItemId already present");
                Console.WriteLine("____________________________________");
                return;
            }
        }
        Console.Write("Enter ItemName:");
        string name = Console.ReadLine();
        Console.Write("Enter Item Description:");
        string description = Console.ReadLine();
        list.Add(new Item(id, name, description));
        Console.WriteLine("Item added successfully!");
        Console.WriteLine("____________________________________");
    }
    public void GetItem()
    {
        Console.Write("Enter the ItemId:");
        int id = int.Parse(Console.ReadLine());
        foreach (Item n in list)
        {
            if (n.GetId() == id)
            {
                Item item = n;
                item.Display();
                Console.WriteLine("____________________________________");
                return;

            }
        }
        Console.WriteLine("Item not found");
        Console.WriteLine("____________________________________");

    }
    public void RemoveItem()
    {
        Item removeitem = null;
        Console.WriteLine("Currently available Item:");
        foreach (Item n in list)
        {
            n.Display();
        }
        Console.Write("Enter ItemId you want to remove:");
        int id = int.Parse(Console.ReadLine());
        foreach (Item n in list)
        {
            if (n.GetId() == id)
            {
                removeitem = n;
            }
        }
        if (removeitem != null)
        {
            list.Remove(removeitem);
            Console.WriteLine("Item removes successfully");
            Console.WriteLine("____________________________________");
        }
        else
        {
            Console.WriteLine("Item doesn't exists");
            Console.WriteLine("____________________________________");
        }
    }
    public void GetAllItem()
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Empty item not available");
            Console.WriteLine("____________________________________");
            return;
        }
        Console.WriteLine("Available Items");
        foreach (Item n in list)
        {
            n.Display();
        }
        Console.WriteLine("____________________________________");
    }
    public void UpdateItem()
    {
        Console.Write("Enter ItemId you want to update:");
        int id = int.Parse(Console.ReadLine());
        foreach (Item n in list)
        {
            if (n.GetId() == id)
            {
                n.Display();
                Console.Write("Rename ItemId:");
                n.Id = int.Parse(Console.ReadLine());
                Console.Write("Rename ItemName:");
                n.Name = Console.ReadLine();
                Console.Write("Rename ItemDescription:");
                n.Description = Console.ReadLine();
                Console.WriteLine("Item updated successfully");
                Console.WriteLine("____________________________________");
            }
        }
    }
}
