using System;
using System.Collections.Generic;

namespace BankSystem
{
    // Class Implementation
    public class BankAccount : IBankOperations
    {
        private double balance;
        private int pin;
        private List<Transaction> transactionHistory;

        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }

        public BankAccount(string accountNumber, string accountHolder, int pin, double initialDeposit = 0)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            this.pin = pin;
            balance = initialDeposit;
            transactionHistory = new List<Transaction>();

            if (initialDeposit > 0)
            {
                transactionHistory.Add(new Transaction("INITIAL", initialDeposit, "Initial deposit"));
            }
        }

        // PIN authentication
        public bool Authenticate(int enteredPin)
        {
            return pin == enteredPin;
        }

        public void ChangePin(int oldPin, int newPin)
        {
            if (pin == oldPin)
            {
                pin = newPin;
                transactionHistory.Add(new Transaction("PIN CHANGE", 0, "PIN changed successfully"));
                Console.WriteLine("PIN changed successfully!");
            }
            else
            {
                throw new InvalidOperationException("Incorrect current PIN!");
            }
        }

        // Deposit implementation
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than 0!");
            }

            balance += amount;
            transactionHistory.Add(new Transaction("DEPOSIT", amount, $"Deposit of {amount:C}"));
            Console.WriteLine($"Successfully deposited {amount:C}. New balance: {balance:C}");
        }

        // Withdraw implementation
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than 0!");
            }

            if (amount > balance)
            {
                throw new InvalidOperationException($"Insufficient funds! Available balance: {balance:C}");
            }

            balance -= amount;
            transactionHistory.Add(new Transaction("WITHDRAWAL", amount, $"Withdrawal of {amount:C}"));
            Console.WriteLine($"Successfully withdrew {amount:C}. New balance: {balance:C}");
        }

        // CheckBalance implementation
        public double CheckBalance()
        {
            transactionHistory.Add(new Transaction("BALANCE CHECK", balance, "Balance inquiry"));
            return balance;
        }

        // Transfer method between accounts
        public void Transfer(BankAccount targetAccount, double amount)
        {
            if (targetAccount == null)
            {
                throw new ArgumentNullException(nameof(targetAccount), "Target account does not exist!");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Transfer amount must be greater than 0!");
            }

            if (amount > balance)
            {
                throw new InvalidOperationException($"Insufficient funds for transfer! Available balance: {balance:C}");
            }

            Withdraw(amount);
            targetAccount.Deposit(amount);

            transactionHistory.Add(new Transaction("TRANSFER OUT", amount, $"Transferred {amount:C} to account {targetAccount.AccountNumber}"));
            targetAccount.transactionHistory.Add(new Transaction("TRANSFER IN", amount, $"Received {amount:C} from account {AccountNumber}"));

            Console.WriteLine($"Successfully transferred {amount:C} to account {targetAccount.AccountNumber}");
        }

        // Get transaction history
        public void ShowTransactionHistory()
        {
            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions found for this account.");
                return;
            }

            Console.WriteLine($"\n=== Transaction History for Account {AccountNumber} ===");
            Console.WriteLine($"Account Holder: {AccountHolder}");
            Console.WriteLine($"Current Balance: {balance:C}");
            Console.WriteLine(new string('-', 70));

            foreach (var transaction in transactionHistory)
            {
                Console.WriteLine(transaction);
            }
            Console.WriteLine(new string('-', 70));
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine($"\nAccount Number: {AccountNumber}");
            Console.WriteLine($"Account Holder: {AccountHolder}");
            Console.WriteLine($"Current Balance: {balance:C}");
        }
    }
}