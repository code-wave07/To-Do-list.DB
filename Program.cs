using Microsoft.EntityFrameworkCore;
using List.Models;
using List.Details;

public class Program
{
    public static async Task Main(string[]args)
    {
        bool running = true;
        while (running)
        {
            using (var context = new ListDbContext())
            {


                Console.WriteLine("Welcome to my To DO list..");
                Console.WriteLine("What do you want to do?");
                Console.WriteLine("1: Add tasks for the day.");
                Console.WriteLine("2: View your added tasks.");
                Console.WriteLine("3: Remove tasks.");
                Console.WriteLine("4: Close Program");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Add tasks.....");
                        string content = Console.ReadLine();
                        Console.WriteLine("Add description..");
                        string description = Console.ReadLine();


                        Item item = new Item
                        {
                            content = content,
                            description = description,
                        };

                        context.items.Add(item);
                        await context.SaveChangesAsync();
                        Console.WriteLine("Task added successfully.\n");
                        break;

                    case "2":
                       
                        var run = await context.items.ToListAsync();
                        Console.WriteLine("List of added Tasks");

                        foreach (var menu in run)
                        {
                            Console.WriteLine($"ID:{menu.id}--Content: {menu.content}-- Description: {menu.description}.\n");
                        }
                        break;

                    case "3":

                        Console.WriteLine("Input the ID of the task to remove.");
                        int number = Convert.ToInt32(Console.ReadLine());

                      
                        var one = await context.items.FirstOrDefaultAsync(x => x.id == number);

                        if (one != null)
                        {
                            context.items.Remove(one);

                            await context.SaveChangesAsync();
                            Console.WriteLine("Task removed successfully!\n");
                        }
                        else
                            Console.WriteLine($"No Task found with the ID:{number}");


                         break;

                    case "4":
                        running = false;
                        Console.WriteLine("Closing...");
                        break;

                    default:
                        Console.WriteLine("invalid option, please choose correctly.");
                        break;
                }

            }
        }
    }
}