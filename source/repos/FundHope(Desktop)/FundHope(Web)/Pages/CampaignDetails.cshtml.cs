using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FundHopeShared;
using FundHopeBLL.Interface;
using FundHopeShared.Campaign;

namespace FundHope_Web_.Pages
{
    public class CampaignDetailsModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public BaseCampaign Campaign { get; private set; }

        public CampaignDetailsModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        public IActionResult OnGet(int id)
        {
            Campaign = _campaignService.GetCampaignById(id);

            if (Campaign == null)
            {
                return RedirectToPage("/Campaigns");
            }
            return Page();
        }
    }
}
