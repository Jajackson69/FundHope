using FundHopeShared.Campaign;
using FundHopeDAL.PaymentStrategy;
using System;
using FundHopeBLL.Campaign;

namespace FundHopeBLL.PaymentStrategy
{
    public class PaymentProcessor
    {
        private IPaymentStrategy _paymentStrategy;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICampaignService _campaignService; 

        public PaymentProcessor(IPaymentRepository paymentRepository, ICampaignService campaignService)
        {
            _paymentRepository = paymentRepository;
            _campaignService = campaignService;
        }

        public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public bool ProcessDonation(decimal donationAmount, int campaignId, int userId)
        {
            if (_paymentStrategy == null)
            {
                throw new InvalidOperationException("Payment strategy not set.");
            }

            try
            {
                // process payment
                _paymentStrategy.ProcessPayment(donationAmount);

                // record the donation to send database after
                var contribution = new Contribution
                {
                    CampaignId = campaignId,
                    UserId = userId,
                    Amount = donationAmount,
                    ContributionDate = DateTime.Now
                };

                _paymentRepository.AddContribution(contribution);

                // update campaign amount via the CampaignService
                _paymentRepository.UpdateCampaignAmountRaised(campaignId, donationAmount);

                Console.WriteLine("Donation processed successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing payment: {ex.Message}");
                return false;
            }
        }
    }

}
