using FundHopeShared.Campaign;
using FundHopeBLL.PaymentStrategy;
using System;

public class PaymentBLL
{
    public void ProcessPayment(string paymentMethod, decimal amount)
    {
        // selects the payment strategy based on the payment method
        IPaymentStrategy paymentStrategy;

        if (paymentMethod.ToLower() == "paypal") //tolower used
        {
            paymentStrategy = new PayPalPaymentStrategy("user@example.com");
        }
        else if (paymentMethod.ToLower() == "creditcard")
        {
            paymentStrategy = new CreditCardPaymentStrategy("1234567812345678", "12/25");
        }
        else
        {
            throw new InvalidOperationException("Invalid payment method");
        }

        // process the payment using the selected strategy
        paymentStrategy.ProcessPayment(amount);
    }
}
