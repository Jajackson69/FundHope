using System;


namespace FundHopeBLL.PaymentStrategy
{
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        private readonly string _email;

        public PayPalPaymentStrategy(string email)
        {
            _email = email;
        }

        public void ProcessPayment(decimal amount)
        {
            // logic for processing PayPal payment
            Console.WriteLine($"Processing PayPal payment of {amount:C} using email {_email}");
        }
    }
}
