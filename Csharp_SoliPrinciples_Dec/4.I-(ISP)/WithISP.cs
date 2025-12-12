using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples_WithISP {                                 //Interface Segregation Principle (ISP)
    interface ICook
    {
        void Cook();
    }

    interface IAccountant
    {
        void ManageAccounts();
    }

    interface ICleaner
    {
        void CleanTables();
    }


    class Chef : ICook
    {
        public void Cook()
        {
            Console.WriteLine("Preparing Food");
            //throw new NotImplementedException();
        }
    }

    class Cleaner : ICleaner
    {
        public void CleanTables()
        {
            Console.WriteLine("Cleaning tables...");
        }
    }

    class Accountant : IAccountant
    {
        public void ManageAccounts()
        {
            Console.WriteLine("Managing restaurant finances...");
        }
    }


    class Program
    {
        static void Main()
        {
            ICook chef = new Chef();
            chef.Cook();

            ICleaner cleaner = new Cleaner();
            cleaner.CleanTables();

            IAccountant accountant = new Accountant();
            accountant.ManageAccounts();
        }
    }

}

// Definition (Simple & Clear):
//A class should not be forced to implement methods that it does not use.

// OR
//Create small, specific interfaces instead of one big, general interface.




//Why ISP is needed?

// If an interface is too large, some classes may not need all the methods inside it.
// This forces them to implement unnecessary methods — which breaks clean design{
