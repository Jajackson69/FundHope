using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeShared
{
    public class CampaignValidator
    {
        public void Validate(BaseCampaign campaign)
        {
            if (campaign.AmountToRaise <= 0)
                throw new ArgumentException("Amount to raise must be greater than zero.");
            // more coding to do here for validation logic and  error handling
        }
    }

}
