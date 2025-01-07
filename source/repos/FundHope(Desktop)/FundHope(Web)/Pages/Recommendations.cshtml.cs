using FundHopeBLL.Campaign;
using FundHopeBLL.User;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace FundHope_Web_.Pages
{
    public class RecommendationsModel : PageModel
    {
        private readonly ICampaignService _campaignService;
        private readonly IUserService _userService;

        public List<BaseCampaign> RecommendedCampaigns { get; set; }
        public bool UserIsLoggedIn { get; set; }

        public RecommendationsModel(ICampaignService campaignService, IUserService userService)
        {
            _campaignService = campaignService;
            _userService = userService;
        }

        public IActionResult OnGet()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            // check if the user is logged in
            if (userId == null)
            {
                UserIsLoggedIn = false;

                // redirect to login page if not logged in
                return RedirectToPage("/Login");
            }

            UserIsLoggedIn = true;

            // get recommended campaigns 
            RecommendedCampaigns = _campaignService.GetRecommendedCampaigns(userId.Value);

            // if no campaigns liked, show a message
            if (RecommendedCampaigns.Count == 0)
            {
                ViewData["NoRecommendations"] = true;
            }

            return Page();
        }
    }
}
