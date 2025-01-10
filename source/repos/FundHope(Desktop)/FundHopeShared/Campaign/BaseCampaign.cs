using FundHopeShared.Campaign;
using System;

namespace FundHopeShared.Campaign
{
    public class BaseCampaign
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public CampaignCategory Category { get; set; } 
        public string Picture { get; set; }
        public string Description { get; set; }
        public string ImageDescription { get; set; }
        public decimal AmountToRaise { get; set; }
        public decimal AmountRaised { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DateLimit { get; set; }
        public string UserName { get; set; }
        public string Status { get; set; }
        public int RecentLikes { get; set; }
        public int TotalLikes { get; set; }
        public bool IsLiked { get; set; }

    }
}
