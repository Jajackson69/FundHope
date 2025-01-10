using FundHopeBLL.Campaign;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class CampaignsListModel : PageModel
{
    private readonly ICampaignService _campaignService;

    public List<BaseCampaign> Campaigns { get; set; }
    public int TotalCampaigns { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 4;
    public int PageNumber { get; set; } = 1;
    public string Filter { get; set; } = "All";
    public int Hours { get; set; }
    public List<int> LikedCampaigns { get; set; } 

    public CampaignsListModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    public IActionResult OnGet(int pageNumber = 1, string filter = "All", int hours = 24)
    {
        PageNumber = pageNumber < 1 ? 1 : pageNumber;
        Filter = filter;
        Hours = hours;

        // Retrieve liked campaigns from session or database only if user is logged in
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId.HasValue)
        {
            LikedCampaigns = _campaignService.GetLikedCampaignsForUser(userId.Value);
        }
        else
        {
            LikedCampaigns = new List<int>(); // Clear or reset likes if user is not logged in
        }

        GetCampaigns();

        return Page();
    }

    private void GetCampaigns()
    {
        TotalCampaigns = _campaignService.GetCampaignsCount();
        TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);

        Campaigns = Filter switch
        {
            "Trending" => _campaignService.GetTrendingCampaigns(Hours, PageNumber, PageSize),
            "TopLiked" => _campaignService.GetTopLikedCampaigns(PageNumber, PageSize),
            _ => _campaignService.GetPagedCampaigns(PageNumber, PageSize)
        };

        if (!Campaigns.Any())
        {
            TempData["Message"] = Filter == "Trending"
                ? "No campaigns are trending right now! Like a campaign to make it trending!"
                : "No campaigns found for this filter!";
        }

        foreach (var campaign in Campaigns)
        {
            campaign.TotalLikes = _campaignService.GetTotalLikesForCampaign(campaign.Id);
            campaign.IsLiked = LikedCampaigns.Contains(campaign.Id); // Add flag for liked campaigns
        }
    }

    public IActionResult OnPostLikeCampaign(int campaignId, CampaignCategory category)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (!userId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "You must be logged in to like a campaign.");
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber, filter = Filter });
        }

        try
        {
            int userIdValue = userId.Value;

            if (_campaignService.HasUserLiked(userIdValue, campaignId, (int)category))
            {
                // User has already liked the campaign, hence unlike it
                _campaignService.RemoveLike(userIdValue, campaignId, (int)category);
            }
            else
            {
                // User has not liked the campaign yet, hence like it
                _campaignService.LikeCampaign(userIdValue, campaignId, (int)category);
            }

            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber, filter = Filter });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An error occurred while liking/unliking the campaign.");
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber, filter = Filter });
        }
    }

}
