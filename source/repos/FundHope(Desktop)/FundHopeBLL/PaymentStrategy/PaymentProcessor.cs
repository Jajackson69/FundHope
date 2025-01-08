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

        // Process the payment and return the payment result message
        public string ProcessPayment(decimal donationAmount)
        {
            // Delegate the payment processing and message generation to the strategy
            return _paymentStrategy.ProcessPayment(donationAmount);
        }

        public string ProcessDonation(decimal donationAmount, int campaignId, int userId)
        {
            if (_paymentStrategy == null)
            {
                throw new InvalidOperationException("Payment strategy not set.");
            }

            try
            {
                // Capture the payment processing result as a string
                string paymentResult = ProcessPayment(donationAmount);

                // Record the donation to send to the database
                var contribution = new Contribution
                {
                    CampaignId = campaignId,
                    UserId = userId,
                    Amount = donationAmount,
                    ContributionDate = DateTime.Now
                };

                _paymentRepository.AddContribution(contribution);

                // Update the campaign amount raised via the repository
                _paymentRepository.UpdateCampaignAmountRaised(campaignId, donationAmount);

                return paymentResult; // Return the payment success message
            }
            catch (Exception ex)
            {
                return $"Error processing payment: {ex.Message}"; // Return error message
            }
        }
    }
}
