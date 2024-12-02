using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FundHopeShared;
using FundHopeBLL;
using FundHopeBLL.Interface;
using FundHopeShared.Campaign;

namespace FundHope_Web_.Pages
{
    public class CampaignOwnerDetailsModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public CampaignOwnerDetailsModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        public BaseCampaign Campaign { get; set; }

        public void OnGet(int id)
        {
            Campaign = _campaignService.GetCampaignById(id);
            if (Campaign == null)
            {
                RedirectToPage("/NotFound"); // Handle not found case
            }
        }

        public IActionResult OnPostDelete(int id)
        {
            var campaign = _campaignService.GetCampaignById(id);
            if (campaign.UserName == HttpContext.Session.GetString("Username")) // Check ownership
            {
                _campaignService.DeleteCampaign(id);
            }
            return RedirectToPage("/Campaigns");
        }
    }
}
