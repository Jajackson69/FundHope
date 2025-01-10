using FundHopeBLL.Campaign;
using FundHopeBLL.User;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class CampaignDetailsModel : PageModel
{
    private readonly ICampaignService _campaignService;
    private readonly IUserService _userService;

    public BaseCampaign Campaign { get; private set; }
    public List<int> LikedCampaigns { get; set; } // To hold liked campaign IDs
    public List<Contribution> TopDonators { get; private set; }

    public CampaignDetailsModel(ICampaignService campaignService, IUserService userService)
    {
        _campaignService = campaignService;
        _userService = userService;
    }

    public IActionResult OnGet(int id)
    {
        Campaign = _campaignService.GetCampaignById(id);
        if (Campaign == null)
        {
            TempData["ErrorMessage"] = "The campaign could not be found.";
            return RedirectToPage("/CampaignsList");
        }

        // Retrieve liked campaigns
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId.HasValue)
        {
            LikedCampaigns = _campaignService.GetLikedCampaignsForUser(userId.Value);
            Campaign.IsLiked = LikedCampaigns.Contains(Campaign.Id);
        }
        else
        {
            LikedCampaigns = new List<int>();
        }

        Campaign.TotalLikes = _campaignService.GetTotalLikesForCampaign(id);

        // Get top 5 donators with usernames
        TopDonators = _campaignService.GetTopDonationsByCampaignId(id, 5);

        // Replace UserId with Username
        foreach (var contribution in TopDonators)
        {
            contribution.Username = _userService.GetUsernameById(contribution.UserId);
        }

        return Page();
    }

    public IActionResult OnPostLikeCampaign(int campaignId, CampaignCategory category)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            TempData["ErrorMessage"] = "You must be logged in to like a campaign.";
            return RedirectToPage("/Login");
        }

        try
        {
            int userIdValue = userId.Value;

            if (_campaignService.HasUserLiked(userIdValue, campaignId, (int)category))
            {
                _campaignService.RemoveLike(userIdValue, campaignId, (int)category);
                TempData["SuccessMessage"] = "You unliked this campaign!";
            }
            else
            {
                _campaignService.LikeCampaign(userIdValue, campaignId, (int)category);
                TempData["SuccessMessage"] = "You liked this campaign!";
            }

            return RedirectToPage(new { id = campaignId });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            return RedirectToPage(new { id = campaignId });
        }
    }
}
