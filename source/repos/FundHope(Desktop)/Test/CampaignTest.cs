using System;
using System.Collections.Generic;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FundHopeBLL.Campaign;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;

namespace Test
{
    [TestClass]
    public class CampaignRelated
    {
        [TestMethod]
        public void GetUserCampaigns_ReturnsCorrectCampaigns()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var expectedCampaigns = new List<BaseCampaign>
            {
                new BaseCampaign { Id = 1, Title = "User Campaign 1" },
                new BaseCampaign { Id = 2, Title = "User Campaign 2" }
            };
            mockRepo.Setup(repo => repo.GetUserCampaigns(It.IsAny<string>())).Returns(expectedCampaigns);
            var service = new CampaignService(mockRepo.Object);

            // Act
            var result = service.GetUserCampaigns("testUser");

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("User Campaign 1", result[0].Title);
            Assert.AreEqual("User Campaign 2", result[1].Title);
        }

        [TestMethod]
        public void GetCampaignById_ReturnsCorrectCampaign()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var expectedCampaign = new BaseCampaign { Id = 1, Title = "Campaign 1" };
            mockRepo.Setup(repo => repo.GetCampaignById(It.IsAny<int>())).Returns(expectedCampaign);
            var service = new CampaignService(mockRepo.Object);

            // Act
            var result = service.GetCampaignById(1);

            // Assert
            Assert.AreEqual(expectedCampaign.Id, result.Id);
            Assert.AreEqual(expectedCampaign.Title, result.Title);
        }

        [TestMethod]
        public void UpdateCampaign_CallsUpdateCampaignOnRepository()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var service = new CampaignService(mockRepo.Object);
            var campaign = new BaseCampaign { Id = 1, Title = "Updated Campaign" };

            // Act
            service.UpdateCampaign(campaign);

            // Assert
            mockRepo.Verify(repo => repo.UpdateCampaign(It.Is<BaseCampaign>(c => c.Id == 1 && c.Title == "Updated Campaign")), Times.Once);
        }

        [TestMethod]
        public void DeleteCampaign_CallsDeleteCampaignOnRepository()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var service = new CampaignService(mockRepo.Object);

            // Act
            service.DeleteCampaign(1);

            // Assert
            mockRepo.Verify(repo => repo.DeleteCampaign(1), Times.Once);
        }

        [TestMethod]
        public void GetRecommendedCampaigns_ReturnsCorrectRecommendations()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var userLikesData = new Dictionary<int, List<int>>
            {
                { 1, new List<int> { 101, 102 } },
                { 2, new List<int> { 101, 103 } }
            };
            mockRepo.Setup(repo => repo.GetLikesForAllUsers()).Returns(userLikesData);
            var recommendedCampaigns = new List<BaseCampaign>
            {
                new BaseCampaign { Id = 101, Title = "Campaign 1" },
                new BaseCampaign { Id = 103, Title = "Campaign 3" }
            };
            mockRepo.Setup(repo => repo.GetCampaignsByIds(It.IsAny<List<int>>())).Returns(recommendedCampaigns);
            var service = new CampaignService(mockRepo.Object);

            // Act
            var result = service.GetRecommendedCampaigns(1);

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(c => c.Id == 101));
            Assert.IsTrue(result.Any(c => c.Id == 103));
        }

        [TestMethod]
        public void CreateCampaign_CallsCreateCampaignOnRepository()
        {
            // Arrange
            var mockRepo = new Mock<ICampaignRepository>();
            var service = new CampaignService(mockRepo.Object);
            var campaign = new BaseCampaign { Id = 1, Title = "New Campaign" };

            // Act
            service.CreateCampaign(campaign);

            // Assert
            mockRepo.Verify(repo => repo.CreateCampaign(It.Is<BaseCampaign>(c => c.Id == 1 && c.Title == "New Campaign")), Times.Once);
        }
    }
}
