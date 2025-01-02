using FundHopeBLL.Campaign;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;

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
        if (pageNumber < 1)
        {
            pageNumber = 1;
        }

        PageNumber = pageNumber;
        Filter = filter;
        Hours = hours;

        if (Filter == "Trending")
        {
            // fetch trending campaigns based on hours
            Campaigns = _campaignService.GetTrendingCampaigns(Hours);
            if (Campaigns.Count == 0)
            {
                TempData["Message"] = "No campaigns are trending right now! Just like any campaign as of right now and it will become trending!";
            }
            TotalCampaigns = Campaigns.Count;
            TotalPages = 1; // trending campaigns are not paginated
        }
        else if (Filter == "TopLiked")
        {
            // fetch top liked campaigns
            Campaigns = _campaignService.GetTopLikedCampaigns();
            TotalCampaigns = Campaigns.Count;
            TotalPages = 1; // top liked campaigns are also not paginated
        }
        else
        {
            // for all campaigns
            TotalCampaigns = _campaignService.GetCampaignsCount();
            TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);
            Campaigns = _campaignService.GetPagedCampaigns(PageNumber, PageSize);
        }

        // populate TotalLikes for each campaign
        foreach (var campaign in Campaigns)
        {
            campaign.TotalLikes = _campaignService.GetTotalLikesForCampaign(campaign.Id);
        }

        // redirect if requested page is greater than total pages
        if (PageNumber > TotalPages && TotalPages > 0)
        {
            return RedirectToPage("/CampaignsList", new { pageNumber = TotalPages, filter = Filter });
        }

        return Page();
    }


    public IActionResult OnPostLikeCampaign(int campaignId, CampaignCategory category)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "You must be logged in to like a campaign.");
            ReloadCampaigns();
            return Page();
        }

        try
        {
            int userIdValue = userId.Value;

            // check if already liked
            if (_campaignService.HasUserLiked(userIdValue, campaignId, (int)category))
            {
                ModelState.AddModelError(string.Empty, "You have already liked this campaign.");
                ReloadCampaigns();
                return Page();
            }

            // like the campaign
            _campaignService.LikeCampaign(userIdValue, campaignId, (int)category);

            // redirect to prevent form resubmission
            return RedirectToPage("/CampaignsList", new { pageNumber = PageNumber });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "An error occurred while liking the campaign.");
            ReloadCampaigns();
            return Page();
        }
    }

    private void ReloadCampaigns()
    {
        if (Filter == "Trending")
        {
            Campaigns = _campaignService.GetTrendingCampaigns(Hours);
            TotalCampaigns = Campaigns.Count;
            TotalPages = 1;
        }
        else if (Filter == "TopLiked")
        {
            Campaigns = _campaignService.GetTopLikedCampaigns();
            TotalCampaigns = Campaigns.Count;
            TotalPages = 1; 
        }
        else
        {
            TotalCampaigns = _campaignService.GetCampaignsCount();
            TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);
            Campaigns = _campaignService.GetPagedCampaigns(PageNumber, PageSize);
        }

        // populate TotalLikes for each campaign after reload
        foreach (var campaign in Campaigns)
        {
            campaign.TotalLikes = _campaignService.GetTotalLikesForCampaign(campaign.Id);
        }
    }
}
