using Microsoft.AspNetCore.Mvc.RazorPages;
using FundHopeBLL.Interface;
using FundHopeShared.Campaign;
using System.Collections.Generic;
using System.Linq;

namespace FundHope_Web_.Pages
{
    public class CampaignsListModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public CampaignsListModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        public List<BaseCampaign> Campaigns { get; set; } = new List<BaseCampaign>();

        public void OnGet()
        {
            // Retrieve all campaigns from the service
            Campaigns = _campaignService.GetAllCampaignsForDisplay(); 
        }
    }
}
