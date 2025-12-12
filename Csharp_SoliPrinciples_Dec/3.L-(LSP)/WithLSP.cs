using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples_WithLSP
{
    abstract class Staff
    {
        public abstract void PerformHelpTask();
    }

    class Chef : Staff
    {
        public override void PerformHelpTask()
        {
            Console.WriteLine("Cooking food...");
        }
    }                                                  //Definition:
 
                               //   > LSP says that child classes must be usable in place of their parent class
                               // without causing errors or changing the expected behaviour
                               //Example:
 
                                     //> A Sparrow can replace a Bird because it can fly,
                                    //but a Penguin cannot replace a Bird with a Fly() method → violates LSP.

    class Cleaner : Staff                          //sao here in this example-mwmber class is not related to staff class
                                                 
    {
        public override void PerformHelpTask()
        {
            Console.WriteLine("Cleaning Desk...");
        }
    }

    class Member    //member class is seperated from staFF class as it is not related ton staff
    {
        public void PlaceOrder()
        {
            Console.WriteLine("Place order...");
        }
    }

    class Program3
    {
        static void Main(string[] args)
        {
            Staff chef = new Chef();

            Staff cleaner = new Cleaner();
            Member cus = new Member();


            cleaner.PerformHelpTask();
            cus.PlaceOrder();

        }
    }
}