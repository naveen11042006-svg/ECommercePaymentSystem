using ECommercePaymentSystem.Models;
namespace ECommercePaymentSystem.Processors
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount): base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("\nPayPal Payment");
            Console.WriteLine("Checking PayPal login...");
            Console.WriteLine("Verifying PayPal account...");
            Console.WriteLine("PayPal Payment Successful!");
        }
    }
}