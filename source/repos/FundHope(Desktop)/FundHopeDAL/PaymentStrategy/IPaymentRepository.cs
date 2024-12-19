using FundHopeShared.Campaign;

namespace FundHopeDAL.PaymentStrategy
{
    public interface IPaymentRepository
    {
        
        void UpdateCampaignAmountRaised(int campaignId, decimal amount);
        void AddContribution(Contribution contribution);
    }
}