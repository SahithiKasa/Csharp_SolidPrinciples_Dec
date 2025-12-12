using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples_WithOCP {  
                                                     //in ocp we should be oprn for extension closed for modification//
                                              //in ocp if we want to modify the existing code we should not change the existing code //
    //interafce

    interface IPaymentMethod
    {                           //we use interfaces to implement common method for all classes so that we can add new classes
                                                   //without modifying existing code...//
        void ProcessPayment();
    }
    class CreditCardPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing credit card payment...");
        }
    }
    class DebitCardPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing Debit card payment...");
        }
    }
    class UPIPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing UPI payment...");
        }
    }                                          
    class PayPalPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing UPI payment...");
        }
    }
    class CryptoPayment : IPaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing Crypto payment...");
        }
    }

    class PaymentProcessor
    {
        private void ProcessPayment(IPaymentMethod paymentMethod)
        {
            paymentMethod.ProcessPayment();
        }

        static void Main()
        {
            PaymentProcessor processor = new PaymentProcessor();

            IPaymentMethod creditCardPayment = new CreditCardPayment();
            processor.ProcessPayment(creditCardPayment);

            IPaymentMethod debitCardPayment = new DebitCardPayment();
            processor.ProcessPayment(debitCardPayment);

            IPaymentMethod upiPayment = new UPIPayment();
            processor.ProcessPayment(upiPayment);

            IPaymentMethod paypalPament = new PayPalPayment();
            processor.ProcessPayment(paypalPament);
        }
    }
}

    
    

