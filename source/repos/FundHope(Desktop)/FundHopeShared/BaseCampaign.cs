using System;

namespace FundHopeShared
{
    public abstract class BaseCampaign
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public Category Category { get; set; } //Uses category class
        public string Picture { get; set; }
        public string Description { get; set; }
        public string ImageDescription { get; set; }
        public decimal AmountToRaise { get; set; }
        public decimal AmountRaised { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime? DateLimit { get; set; }
        public string UserName { get; set; }

        // Abstract method to get category name
        public abstract string GetCategoryName();
    }
}
