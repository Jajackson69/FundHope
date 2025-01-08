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

        public string ProcessPayment(decimal amount)
        {
            return $"Payment of {amount:C} successfully processed using PayPal with email {_email}.";
        }
    }
}
