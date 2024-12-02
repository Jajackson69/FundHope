using FundHopeBLL;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;
using Moq;

public class CampaignServiceTests
{
    [Fact]
    public void GetCampaignById_ShouldReturnCorrectCampaign()
    {
        // Arrange
        var mockRepo = new Mock<ICampaignRepository>();
        var expectedCampaign = new BaseCampaign { Id = 1, Title = "Test Campaign" };
        mockRepo.Setup(repo => repo.GetCampaignById(It.IsAny<int>())).Returns(expectedCampaign);

        var service = new CampaignService(mockRepo.Object);

        // Act
        var result = service.GetCampaignById(1);

        // Assert
        Assert.Equal(expectedCampaign, result);
    }
}
