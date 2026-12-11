using ECommercePaymentSystem.Models;
namespace ECommercePaymentSystem.Processors
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount): base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("\nCredit Card Payment");
            Console.WriteLine("Validating card details...");
            Console.WriteLine("Checking card authorization...");
            Console.WriteLine("Credit Card Payment Successful!");
        }
    }
}