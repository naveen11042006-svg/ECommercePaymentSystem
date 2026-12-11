namespace ECommercePaymentSystem.Models
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }
        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }
        public abstract void ProcessPayment();
        public void PrintReceipt()
        {
            Console.WriteLine("\n--- Payment Receipt ---");
            Console.WriteLine($"Amount: Rs.{Amount}");
            Console.WriteLine("Payment completed successfully!");
        }
    }
}