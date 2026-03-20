using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    // Interface Design
    public interface IBankOperations
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        double CheckBalance();
    }
}
