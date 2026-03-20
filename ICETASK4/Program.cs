using System;

namespace BankSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();

            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=========================================");
                    Console.WriteLine("     WELCOME TO THE BANKING SYSTEM      ");
                    Console.WriteLine("=========================================");
                    Console.WriteLine("1. Create New Account");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Exit");
                    Console.Write("\nSelect an option (1-3): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            bank.CreateAccount();
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                        case "2":
                            if (bank.Login())
                            {
                                bank.ShowMainMenu();
                            }
                            else
                            {
                                Console.WriteLine("\nPress any key to continue...");
                                Console.ReadKey();
                            }
                            break;
                        case "3":
                            Console.WriteLine("\nThank you for using our banking system. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("Invalid option! Please select 1, 2, or 3.");
                            Console.WriteLine("\nPress any key to continue...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}