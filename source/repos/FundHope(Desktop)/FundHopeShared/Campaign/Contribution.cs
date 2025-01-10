using System;

namespace FundHopeShared.Campaign
{
    public class Contribution
    {
        public int CampaignId { get; set; } 
        public int UserId { get; set; } 
        public string Username { get; set; }
        public decimal Amount { get; set; } 
        public DateTime ContributionDate { get; set; } 

    }
}
