using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeBLL.PaymentStrategy
{
    public interface IPaymentStrategy
    {
        void ProcessPayment(decimal amount);
    }

}
