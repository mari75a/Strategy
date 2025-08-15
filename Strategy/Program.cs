using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{


    public interface PaymentStrategy
    {
        void Pay(int amount);
    }

    public class CreditCardPayment : PaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card.");
        }
    }

    public class PayPalPayment : PaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal.");
        }
    }

    public class paymentContext
    {
        private PaymentStrategy _paymentStrategy;
       
        public void SetPaymentStrategy(PaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }
        public void Pay(int amount)
        {
            _paymentStrategy.Pay(amount);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

           paymentContext pc= new paymentContext();
            pc.SetPaymentStrategy(new CreditCardPayment());
            pc.Pay(100);
            pc.SetPaymentStrategy(new PayPalPayment());
            pc.Pay(200);
            Console.ReadLine();
        }
    }
}
