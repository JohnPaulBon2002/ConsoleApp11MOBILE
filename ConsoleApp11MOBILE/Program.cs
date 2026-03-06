using System;
using System.Collections.Generic;
using MobileBankingApp.Services;
using MobileBankingApp.Models;
using MobileBankingApp.Accounts;

namespace MobileBankingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Mobile Banking System";
            BankSystem bankSystem = new BankSystem();
            bool running = true;

            while (running)
            {
                try
                {
                    if (!bankSystem.IsLoggedIn)
                    {
                        ShowMainMenu();
                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                bankSystem.CreateAccount();
                                break;
                            case "2":
                                if (bankSystem.Login())
                                {
                                    ShowUserMenu(bankSystem);
                                }
                                break;
                            case "3":
                                running = false;
                                Console.WriteLine();
                                Console.WriteLine("Thank you for using Mobile Banking. Goodbye.");
                                break;
                            default:
                                Console.WriteLine("Invalid option. Please try again.");
                                break;
                        }
                    }

                    if (running)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"System Error: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("MOBILE BANKING SYSTEM");
            Console.WriteLine();
            Console.WriteLine("1. Create New Account");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.WriteLine();
            Console.Write("Select option: ");
        }

        static void ShowUserMenu(BankSystem bankSystem)
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Console.WriteLine($"Welcome, {bankSystem.CurrentUser.AccountHolderName}");
                Console.WriteLine($"Mobile Number: {bankSystem.CurrentUser.MobileNumber}");
                Console.WriteLine();
                Console.WriteLine("1. View Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Transaction History");
                Console.WriteLine("6. Account Information");
                Console.WriteLine("7. Logout");
                Console.WriteLine();
                Console.Write("Select option: ");

                try
                {
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            bankSystem.CurrentUser.ShowBalance();
                            break;
                        case "2":
                            bankSystem.Deposit();
                            break;
                        case "3":
                            bankSystem.Withdraw();
                            break;
                        case "4":
                            bankSystem.Transfer();
                            break;
                        case "5":
                            bankSystem.ShowTransactionHistory();
                            break;
                        case "6":
                            bankSystem.CurrentUser.DisplayAccountInfo();
                            break;
                        case "7":
                            bankSystem.Logout();
                            loggedIn = false;
                            break;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }

                    if (loggedIn)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}