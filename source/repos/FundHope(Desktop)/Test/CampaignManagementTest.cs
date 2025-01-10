using FundHopeBLL.CampaignManagement;
using FundHopeDAL.CampaignManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;

namespace CampaignManagementTests
{
    [TestClass]
    public class CampaignManagementServiceTests
    {
        private Mock<ICampaignManagementRepository> _mockRepo;
        private CampaignManagementService _campaignManagementService;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockRepo = new Mock<ICampaignManagementRepository>();
            _campaignManagementService = new CampaignManagementService(_mockRepo.Object);
        }

        [TestMethod]
        public void GetAllCampaigns_ReturnsDataTable()
        {
            // Arrange
            var expectedTable = new DataTable();
            expectedTable.Columns.Add("Id", typeof(int));
            expectedTable.Columns.Add("Title", typeof(string));
            _mockRepo.Setup(repo => repo.GetAllCampaigns()).Returns(expectedTable);

            // Act
            var result = _campaignManagementService.GetAllCampaigns();

            // Assert
            Assert.AreEqual(expectedTable, result);
            _mockRepo.Verify(repo => repo.GetAllCampaigns(), Times.Once);
        }

        [TestMethod]
        public void ApproveCampaign_CallsRepositoryMethod()
        {
            // Arrange
            int campaignId = 1;

            // Act
            _campaignManagementService.ApproveCampaign(campaignId);

            // Assert
            _mockRepo.Verify(repo => repo.ApproveCampaign(campaignId), Times.Once);
        }

        [TestMethod]
        public void DisapproveCampaign_CallsRepositoryMethod()
        {
            // Arrange
            int campaignId = 2;

            // Act
            _campaignManagementService.DisapproveCampaign(campaignId);

            // Assert
            _mockRepo.Verify(repo => repo.DisapproveCampaign(campaignId), Times.Once);
        }

        [TestMethod]
        public void DeleteSpecificCampaign_CallsRepositoryMethod()
        {
            // Arrange
            int campaignId = 3;
            string reason = "Outdated campaign";

            // Act
            _campaignManagementService.DeleteSpecificCampaign(campaignId, reason);

            // Assert
            _mockRepo.Verify(repo => repo.DeleteSpecificCampaign(campaignId, reason), Times.Once);
        }

        [TestMethod]
        public void SetInactiveStatus_CallsRepositoryMethod()
        {
            // Arrange
            int campaignId = 4;

            // Act
            _campaignManagementService.SetInactiveStatus(campaignId);

            // Assert
            _mockRepo.Verify(repo => repo.SetInactiveStatus(campaignId), Times.Once);
        }

        [TestMethod]
        public void SetActiveStatus_CallsRepositoryMethod()
        {
            // Arrange
            int campaignId = 5;

            // Act
            _campaignManagementService.SetActiveStatus(campaignId);

            // Assert
            _mockRepo.Verify(repo => repo.SetActiveStatus(campaignId), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetPaymentsByCampaignAndDateRange_InvalidDateRange_ThrowsException()
        {
            // Arrange
            int campaignId = 6;
            DateTime startDate = DateTime.Now.AddDays(1);
            DateTime endDate = DateTime.Now;

            // Act
            _campaignManagementService.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate);
        }

        [TestMethod]
        public void GetPaymentsByCampaignAndDateRange_ValidDateRange_ReturnsDataTable()
        {
            // Arrange
            int campaignId = 7;
            DateTime startDate = DateTime.Now.AddDays(-10);
            DateTime endDate = DateTime.Now;
            var expectedTable = new DataTable();
            _mockRepo.Setup(repo => repo.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate)).Returns(expectedTable);

            // Act
            var result = _campaignManagementService.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate);

            // Assert
            Assert.AreEqual(expectedTable, result);
            _mockRepo.Verify(repo => repo.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate), Times.Once);
        }

        [TestMethod]
        public void GetFilteredCampaigns_WithFilters_ReturnsDataTable()
        {
            // Arrange
            string category = "Health";
            string status = "Active";
            decimal? minAmount = 1000;
            decimal? maxAmount = 10000;
            var expectedTable = new DataTable();
            _mockRepo.Setup(repo => repo.GetFilteredCampaigns(category, status, minAmount, maxAmount, null, null)).Returns(expectedTable);

            // Act
            var result = _campaignManagementService.GetFilteredCampaigns(category, status, minAmount, maxAmount);

            // Assert
            Assert.AreEqual(expectedTable, result);
            _mockRepo.Verify(repo => repo.GetFilteredCampaigns(category, status, minAmount, maxAmount, null, null), Times.Once);
        }
    }
}
