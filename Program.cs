using ECommercePaymentSystem.Models;
using ECommercePaymentSystem.Processors;
namespace ECommercePaymentSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("E-Commerce Payment System");
            decimal amount = ReadAmount();
            PaymentProcessor payment = ReadPaymentMethod(amount);
            Console.WriteLine("\n========================");
            payment.ProcessPayment();
            payment.PrintReceipt();
            Console.WriteLine("\nAll transactions processed.");
        }
        private static decimal ReadAmount()
        {
            decimal amount;

            do
            {
                Console.Write("Enter payment amount (Rs.): ");
            }
            while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0);

            return amount;
        }
        private static PaymentProcessor ReadPaymentMethod(decimal amount)
        {
            while (true)
            {
                Console.WriteLine("\nSelect payment method:");
                Console.WriteLine("1. Credit Card");
                Console.WriteLine("2. PayPal");
                Console.Write("Enter choice (1 or 2): ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    return new CreditCardProcessor(amount);
                }
                if (choice == "2")
                {
                    return new PayPalProcessor(amount);
                }
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }
        }
    }
}