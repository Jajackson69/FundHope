using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeBLL.PaymentStrategy
{
    public interface IPaymentStrategy
    {
        string ProcessPayment(decimal amount);
    }

}
