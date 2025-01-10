using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using FundHopeDAL;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;
using FundHopeBLL.Campaign;

namespace Test
{
    [TestClass]
    public class RecommendationAlgorithm
    {
        private Mock<ICampaignRepository> _mockCampaignRepository;
        private CampaignService _recommendationService;

        [TestInitialize]
        public void Setup()
        {
            // Initialize Mock
            _mockCampaignRepository = new Mock<ICampaignRepository>();

            // Initialize Service
            _recommendationService = new CampaignService(_mockCampaignRepository.Object);
        }

        [TestMethod]
        public void GetRecommendedCampaigns_ReturnsExpectedResults()
        {
            // Arrange
            int testUserId = 1;

            var mockLikesData = new Dictionary<int, List<int>>
            {
                { 1, new List<int> { 101, 102, 103 } },
                { 2, new List<int> { 101, 104, 105 } },
                { 3, new List<int> { 103, 104, 106 } }
            };

            _mockCampaignRepository.Setup(m => m.GetLikesForAllUsers()).Returns(mockLikesData);

            var mockCampaigns = new List<BaseCampaign>
            {
                new BaseCampaign { Id = 101, Title = "Campaign 1" },
                new BaseCampaign { Id = 102, Title = "Campaign 2" },
                new BaseCampaign { Id = 103, Title = "Campaign 3" },
                new BaseCampaign { Id = 104, Title = "Campaign 4" },
                new BaseCampaign { Id = 106, Title = "Campaign 5" }
            };

            _mockCampaignRepository.Setup(m => m.GetCampaignsByIds(It.IsAny<List<int>>()))
                                  .Returns((List<int> ids) => mockCampaigns.Where(c => ids.Contains(c.Id)).ToList());

            // Act
            var recommendedCampaigns = _recommendationService.GetRecommendedCampaigns(testUserId);

            // Assert
            Assert.IsNotNull(recommendedCampaigns);
            Assert.AreEqual(2, recommendedCampaigns.Count); // Expected number should match here
            Assert.IsTrue(recommendedCampaigns.Any(c => c.Id == 104));
            Assert.IsTrue(recommendedCampaigns.Any(c => c.Id == 106));
        }
    }
}
