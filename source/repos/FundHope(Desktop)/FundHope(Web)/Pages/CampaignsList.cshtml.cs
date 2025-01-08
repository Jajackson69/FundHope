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

    public CampaignsListModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    public IActionResult OnGet(int pageNumber = 1, string filter = "All", int hours = 24)
    {
        PageNumber = pageNumber < 1 ? 1 : pageNumber;
        Filter = filter;
        Hours = hours;

        // Ensure proper pagination and filter handling
        if (Filter == "Trending")
        {
            GetCampaignsForFilter(hours: hours);
        }
        else if (Filter == "TopLiked")
        {
            GetCampaignsForFilter();
        }
        else
        {
            GetCampaignsForFilter();
        }

        return Page();
    }

    private void GetCampaignsForFilter(int hours = 24)
    {
        TotalCampaigns = _campaignService.GetCampaignsCount();
        TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);

        switch (Filter)
        {
            case "Trending":
                Campaigns = _campaignService.GetTrendingCampaigns(Hours, PageNumber, PageSize);
                break;
            case "TopLiked":
                Campaigns = _campaignService.GetTopLikedCampaigns(PageNumber, PageSize);
                break;
            default:
                Campaigns = _campaignService.GetPagedCampaigns(PageNumber, PageSize);
                break;
        }

        if (Campaigns.Count == 0)
        {
            TempData["Message"] = Filter == "Trending"
                ? "No campaigns are trending right now! Like a campaign to make it trending!"
                : "No campaigns found for this filter!";
        }

        // populate TotalLikes for each campaign
        foreach (var campaign in Campaigns)
        {
            campaign.TotalLikes = _campaignService.GetTotalLikesForCampaign(campaign.Id);
        }
    }

    public IActionResult OnPostLikeCampaign(int campaignId, CampaignCategory category)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");

        if (!userId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "You must be logged in to like a campaign.");
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber });
        }

        try
        {
            int userIdValue = userId.Value;

            // check if already liked
            if (_campaignService.HasUserLiked(userIdValue, campaignId, (int)category))
            {
                ModelState.AddModelError(string.Empty, "You have already liked this campaign.");
                return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber });
            }

            _campaignService.LikeCampaign(userIdValue, campaignId, (int)category);
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An error occurred while liking the campaign.");
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber });
        }
    }
}
