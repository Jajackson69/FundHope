using FundHopeBLL.PaymentStrategy;
using System.Globalization;
using System.Text.RegularExpressions;
using System;

public class CreditCardPaymentStrategy : IPaymentStrategy
{
    private readonly string _cardNumber;
    private readonly string _expirationDate;

    public CreditCardPaymentStrategy(string cardNumber, string expirationDate)
    {
        // validate Card Number: Must be at least 16 digits
        if (string.IsNullOrWhiteSpace(cardNumber) || !Regex.IsMatch(cardNumber, @"^\d{16,}$"))
        {
            throw new ArgumentException("Invalid card number. It must be at least 16 digits.");
        }
        _cardNumber = cardNumber;

        // validation for expiry date must be in MM/YY
        if (string.IsNullOrWhiteSpace(expirationDate) || !Regex.IsMatch(expirationDate, @"^(0[1-9]|1[0-2])\/\d{2}$"))
        {
            throw new ArgumentException("Invalid expiration date. It must be in MM/YY format.");
        }

        DateTime expirationDateTime;
        if (!DateTime.TryParseExact(expirationDate, "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out expirationDateTime))
        {
            throw new ArgumentException("Invalid expiration date. It must be in MM/YY format.");
        }

        if (expirationDateTime <= DateTime.Now)
        {
            throw new ArgumentException("Expiration date must be later than today's date.");
        }

        _expirationDate = expirationDate;
    }

    public void ProcessPayment(decimal amount)
    {
        
        Console.WriteLine($"Processing payment of {amount:C} using Credit Card ending in {_cardNumber.Substring(_cardNumber.Length - 4)}");
    }
}
