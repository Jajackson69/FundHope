using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeShared.BaseUser
{
    public class Payment
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
