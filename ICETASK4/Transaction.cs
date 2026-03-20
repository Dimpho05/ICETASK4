using System;

namespace BankSystem
{
    // Transaction class to store transaction history
    public class Transaction
    {
        public string Type { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public Transaction(string type, double amount, string description)
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Date.ToString("yyyy-MM-dd HH:mm:ss")} | {Type,-10} | Amount: {Amount,10:C} | {Description}";
        }
    }
}