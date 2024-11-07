namespace FundHopeShared
{
    public class ConcreteCampaign : BaseCampaign
    {
        // Default constructor
        public ConcreteCampaign() { }

        // Implementation of the abstract method
        public override string GetCategoryName()
        {
            // Assuming Category is of type 'Category' and has a property 'Name'
            return this.Category?.Name ?? "Unknown Category"; // Safely get the name or return a default value
        }
    }
}
