namespace Practice_Task
{
    class Program
    {
        public static bool ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        {
            if (paymentMethod == null) return false;
            return paymentMethod.Charge(amount);
        }
        static void Main(string[] args)
        {
            CreditCard card01 = new CreditCard(500, 300);
            bool Result = ProcessPayment(card01, 700);
            if (Result)
            {
                Console.WriteLine("Payment Successfully");
                Console.WriteLine($"Your Current Balance : {card01.Balance}");
            }
            else
                Console.WriteLine("Payment Failed , Insufficient Balance");

            DebitCard card02 = new DebitCard(500);
            bool Result02 = ProcessPayment(card02, 700);
            if (Result02)
            {
                Console.WriteLine("Payment Successfully");
                Console.WriteLine($"Your Current Balance : {card02.Balance}");
            }
            else
                Console.WriteLine("Payment Failed , Insufficient Balance");
        }
    }
}
