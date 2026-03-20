using System;
using System.Collections.Generic;

namespace BankSystem
{
    // Bank class to manage multiple accounts
    public class Bank
    {
        private Dictionary<string, BankAccount> accounts;
        private BankAccount currentAccount;

        public Bank()
        {
            accounts = new Dictionary<string, BankAccount>();
        }

        public void CreateAccount()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Create New Account ===\n");

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine();

                if (accounts.ContainsKey(accountNumber))
                {
                    Console.WriteLine("Account number already exists!");
                    return;
                }

                Console.Write("Enter Account Holder Name: ");
                string accountHolder = Console.ReadLine();

                int pin;
                Console.Write("Enter 4-digit PIN: ");
                if (!int.TryParse(Console.ReadLine(), out pin) || pin < 1000 || pin > 9999)
                {
                    Console.WriteLine("Invalid PIN! Please enter a 4-digit number.");
                    return;
                }

                double initialDeposit;
                Console.Write("Enter Initial Deposit Amount: ");
                if (!double.TryParse(Console.ReadLine(), out initialDeposit) || initialDeposit < 0)
                {
                    Console.WriteLine("Invalid initial deposit amount!");
                    return;
                }

                BankAccount newAccount = new BankAccount(accountNumber, accountHolder, pin, initialDeposit);
                accounts.Add(accountNumber, newAccount);

                Console.WriteLine($"\nAccount created successfully! Account Number: {accountNumber}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating account: {ex.Message}");
            }
        }

        public bool Login()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Login to Your Account ===\n");

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine();

                if (!accounts.ContainsKey(accountNumber))
                {
                    Console.WriteLine("Account not found!");
                    return false;
                }

                Console.Write("Enter PIN: ");
                int pin;
                if (!int.TryParse(Console.ReadLine(), out pin))
                {
                    Console.WriteLine("Invalid PIN format!");
                    return false;
                }

                BankAccount account = accounts[accountNumber];
                if (account.Authenticate(pin))
                {
                    currentAccount = account;
                    Console.WriteLine($"\nLogin successful! Welcome {currentAccount.AccountHolder}!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Incorrect PIN!");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                return false;
            }
        }

        public void Logout()
        {
            currentAccount = null;
            Console.WriteLine("Logged out successfully!");
        }

        public void ShowMainMenu()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine($"=== Welcome {currentAccount?.AccountHolder} ===");
                    Console.WriteLine("=== Banking System Menu ===");
                    Console.WriteLine("1. Deposit");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Check Balance");
                    Console.WriteLine("4. Transfer Money");
                    Console.WriteLine("5. Transaction History");
                    Console.WriteLine("6. Change PIN");
                    Console.WriteLine("7. Account Info");
                    Console.WriteLine("8. Logout");
                    Console.WriteLine("9. Exit");
                    Console.Write("\nSelect an option (1-9): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            DepositMenu();
                            break;
                        case "2":
                            WithdrawMenu();
                            break;
                        case "3":
                            CheckBalanceMenu();
                            break;
                        case "4":
                            TransferMenu();
                            break;
                        case "5":
                            TransactionHistoryMenu();
                            break;
                        case "6":
                            ChangePinMenu();
                            break;
                        case "7":
                            currentAccount.DisplayAccountInfo();
                            break;
                        case "8":
                            Logout();
                            return;
                        case "9":
                            Console.WriteLine("\nThank you for using our banking system. Goodbye!");
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Invalid option! Please select 1-9.");
                            break;
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void DepositMenu()
        {
            try
            {
                Console.Write("\nEnter amount to deposit: ");
                double amount = double.Parse(Console.ReadLine());
                currentAccount.Deposit(amount);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void WithdrawMenu()
        {
            try
            {
                Console.Write("\nEnter amount to withdraw: ");
                double amount = double.Parse(Console.ReadLine());
                currentAccount.Withdraw(amount);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void CheckBalanceMenu()
        {
            double balance = currentAccount.CheckBalance();
            Console.WriteLine($"\nYour current balance is: {balance:C}");
        }

        private void TransferMenu()
        {
            try
            {
                Console.Write("\nEnter target account number: ");
                string targetAccountNumber = Console.ReadLine();

                if (!accounts.ContainsKey(targetAccountNumber))
                {
                    Console.WriteLine("Target account not found!");
                    return;
                }

                BankAccount targetAccount = accounts[targetAccountNumber];

                Console.Write("Enter amount to transfer: ");
                double amount = double.Parse(Console.ReadLine());

                currentAccount.Transfer(targetAccount, amount);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void TransactionHistoryMenu()
        {
            currentAccount.ShowTransactionHistory();
        }

        private void ChangePinMenu()
        {
            try
            {
                Console.Write("\nEnter current PIN: ");
                int oldPin;
                if (!int.TryParse(Console.ReadLine(), out oldPin))
                {
                    Console.WriteLine("Invalid PIN format!");
                    return;
                }

                Console.Write("Enter new 4-digit PIN: ");
                int newPin;
                if (!int.TryParse(Console.ReadLine(), out newPin) || newPin < 1000 || newPin > 9999)
                {
                    Console.WriteLine("Invalid PIN! Please enter a 4-digit number.");
                    return;
                }

                currentAccount.ChangePin(oldPin, newPin);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}