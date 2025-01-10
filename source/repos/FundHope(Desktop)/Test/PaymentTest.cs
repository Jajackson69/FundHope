using FundHopeBLL.Campaign;
using FundHopeBLL.PaymentStrategy;
using FundHopeDAL.PaymentStrategy;
using FundHopeShared.Campaign;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace PaymentStrategyTests
{
    [TestClass]
    public class PaymentProcessorTests
    {
        private Mock<IPaymentRepository> _mockPaymentRepository;
        private Mock<ICampaignService> _mockCampaignService;
        private PaymentProcessor _paymentProcessor;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockPaymentRepository = new Mock<IPaymentRepository>();
            _mockCampaignService = new Mock<ICampaignService>();
            _paymentProcessor = new PaymentProcessor(_mockPaymentRepository.Object, _mockCampaignService.Object);
        }

        [TestMethod]
        public void ProcessPayment_WithPayPalStrategy_ReturnsSuccessMessage()
        {
            // Arrange
            decimal donationAmount = 100;
            var paymentStrategy = new PayPalPaymentStrategy("user@example.com");
            _paymentProcessor.SetPaymentStrategy(paymentStrategy);

            // Act
            string result = _paymentProcessor.ProcessPayment(donationAmount);

            // Assert
            Assert.AreEqual($"Payment of {donationAmount:C} successfully processed using PayPal with email user@example.com.", result);
        }

        [TestMethod]
        public void ProcessPayment_WithCreditCardStrategy_ReturnsSuccessMessage()
        {
            // Arrange
            decimal donationAmount = 150;
            var paymentStrategy = new CreditCardPaymentStrategy("1234567812345678", "12/25");
            _paymentProcessor.SetPaymentStrategy(paymentStrategy);

            // Act
            string result = _paymentProcessor.ProcessPayment(donationAmount);

            // Assert
            Assert.AreEqual($"Payment of {donationAmount:C} successfully processed using Credit Card ending in 5678.", result);
        }

        [TestMethod]
        public void ProcessDonation_WithValidData_UpdatesDatabase()
        {
            // Arrange
            int campaignId = 1;
            int userId = 42;
            decimal donationAmount = 200;

            var paymentStrategy = new PayPalPaymentStrategy("user@example.com");
            _paymentProcessor.SetPaymentStrategy(paymentStrategy);

            // Act
            string result = _paymentProcessor.ProcessDonation(donationAmount, campaignId, userId);

            // Assert
            Assert.AreEqual($"Payment of {donationAmount:C} successfully processed using PayPal with email user@example.com.", result);

            // Verify that AddContribution was called
            _mockPaymentRepository.Verify(repo => repo.AddContribution(It.Is<Contribution>(c =>
                c.CampaignId == campaignId &&
                c.UserId == userId &&
                c.Amount == donationAmount
            )), Times.Once);

            // Verify that UpdateCampaignAmountRaised was called
            _mockPaymentRepository.Verify(repo => repo.UpdateCampaignAmountRaised(campaignId, donationAmount), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void ProcessDonation_WithoutSettingStrategy_ThrowsException()
        {
            // Arrange
            int campaignId = 1;
            int userId = 42;
            decimal donationAmount = 100;

            // Act
            _paymentProcessor.ProcessDonation(donationAmount, campaignId, userId);
        }

        [TestMethod]
        public void AddContribution_StoresInRepository()
        {
            // Arrange
            var contribution = new Contribution
            {
                CampaignId = 1,
                UserId = 2,
                Amount = 50,
                ContributionDate = DateTime.Now
            };

            // Act
            _mockPaymentRepository.Object.AddContribution(contribution);

            // Verify that AddContribution was called
            _mockPaymentRepository.Verify(repo => repo.AddContribution(It.Is<Contribution>(c =>
                c.CampaignId == contribution.CampaignId &&
                c.UserId == contribution.UserId &&
                c.Amount == contribution.Amount
            )), Times.Once);
        }
    }
}
