/* Project Name: Coin Jar
 * Name: Charl Levin
 * Date: 1/9/2026
 * Period: 2 C#
 * Project Description: A program that replicates a coin jar that can hold coins and calculates the total amount of money in the jar.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U6_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Welcome to CoinJar.exe!"); 
            Console.WriteLine("\nThis program simulates a coin jar that can hold different types of coins and calculates the total amount of money in the jar.");
            Console.WriteLine("\nEnter any key to continue.");
            Console.ReadLine();
            Console.Clear();
            int choice;
            CoinJar jar = new CoinJar(); //create coin jar object
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Select a coin to add to the jar:");
                Console.WriteLine("\n0. Exit");
                Console.WriteLine("1. Penny (1 cent)");
                Console.WriteLine("2. Nickel (5 cents)");
                Console.WriteLine("3. Dime (10 cents)");
                Console.WriteLine("4. Quarter (25 cents)");
                Console.WriteLine("5. View total amount in jar");
                while (true) //input validation loop
                {
                    if (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 5) //validate input
                    {
                        Console.WriteLine("Invalid choice. Please enter an integer between 0 and 5.");
                        continue;
                    }
                    break;
                }

                if (choice == 0) //exit choice
                {
                    Console.WriteLine("Exiting program. Goodbye!");
                    break;
                }
                else if (choice == 1) //penny choice
                {
                    Console.Clear();
                    Console.WriteLine("Enter the number of pennies to add:");
                    while (true)
                    {
                        if (!int.TryParse(Console.ReadLine(), out int count) || count < 0) //validate input
                        {
                            Console.WriteLine("Invalid count. Please enter a non-negative 32-bit integer.");
                            continue;
                        }
                        Coin p = new Penny(count); //create penny object
                        jar.AddCoin(p);
                        Console.WriteLine($"{p.Count} pennies ({p.GetValue():C}) added to the jar.");
                        Console.WriteLine("\nEnter any key to continue.");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    }
                }
                else if (choice == 2) //nickel choice
                {
                    Console.Clear();
                    Console.WriteLine("Enter the number of nickles to add:");
                    while (true)
                    {
                        if (!int.TryParse(Console.ReadLine(), out int count) || count < 0) //validate input
                        {
                            Console.WriteLine("Invalid count. Please enter a non-negative 32-bit integer.");
                            continue;
                        }
                        Coin n = new Nickel(count); //create nickel object
                        jar.AddCoin(n);
                        Console.WriteLine($"{n.Count} nickels ({n.GetValue():C}) added to the jar.");
                        Console.WriteLine("\nEnter any key to continue.");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    }
                }
                else if (choice == 3) //dime choice
                {
                    Console.Clear();
                    Console.WriteLine("Enter the number of dimes to add:");
                    while (true)
                    {
                        if (!int.TryParse(Console.ReadLine(), out int count) || count < 0) //validate input
                        {
                            Console.WriteLine("Invalid count. Please enter a non-negative 32-bit integer.");
                            continue;
                        }
                        Coin d = new Dime(count); //create dime object
                        jar.AddCoin(d);
                        Console.WriteLine($"{d.Count} dimes ({d.GetValue():C}) added to the jar.");
                        Console.WriteLine("\nEnter any key to continue.");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    }
                }
                else if (choice == 4) //quarter choice
                {
                    Console.Clear();
                    Console.WriteLine("Enter the number of quarters to add:");
                    while (true)
                    {
                        if (!int.TryParse(Console.ReadLine(), out int count) || count < 0) //validate input
                        {
                            Console.WriteLine("Invalid count. Please enter a non-negative 32-bit integer.");
                            continue;
                        }
                        Coin q = new Quarter(count); //create quarter object
                        jar.AddCoin(q);
                        Console.WriteLine($"{q.Count} quarters ({q.GetValue():C}) added to the jar.");
                        Console.WriteLine("\nEnter any key to continue.");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    }
                }
                else if (choice == 5) //view total $$ choice
                {
                    Console.Clear();
                    Console.WriteLine($"Total amount in jar: ${jar.GetTotalValue():0.00}");
                    Console.WriteLine("\nEnter any key to continue.");
                    Console.ReadLine();
                    continue;
                }
            }
        }
    }
}
