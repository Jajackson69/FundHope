using FundHopeDAL;
using System.Data;
using Xunit; 

public class CampaignTests
{
    [Fact]
    public void TestGetFilteredCampaigns()
    {
        // Arrange: Create an instance of the repository
        var repo = new CampaignManagementRepository();

        // Act: Call the method with specific filters
        var result = repo.GetFilteredCampaigns(category: "Health", status: "Active");

        // Assert: Ensure results are not null
        Assert.NotNull(result);

        // Assert: Ensure there are results returned
        Assert.True(result.Rows.Count > 0);

        // Assert: Ensure all rows returned match the expected category value
        Assert.All(result.Rows.Cast<DataRow>(), row => Assert.Equal("Health", row["Category"]));
    }
}
