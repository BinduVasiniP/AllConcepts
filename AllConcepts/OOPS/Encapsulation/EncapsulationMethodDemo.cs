using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllConcepts.OOPS.Encapsulation
{
    class BankAccount
    {
        private int balance;  // private data cannot be accessed directly

        // Setter (write)
        public void SetBalance(int amount)
        {
            if (amount >= 0)     // validation
            {
                balance = amount;
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
        }

        // Getter (read)
        public int GetBalance()
        {
            return balance;
        }
    }

    class EncapsulationMethodDemo
    {
        static void Main()
        {
            BankAccount account = new BankAccount();

            account.SetBalance(5000);      // setting value safely
            Console.WriteLine("Balance: " + account.GetBalance());
        }
    }
}
