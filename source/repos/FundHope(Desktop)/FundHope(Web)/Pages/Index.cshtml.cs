using FundHopeBLL.AdminPanel;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FundHope_Web_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IAdminPanelService _adminPanelService;

        public int TotalCampaigns { get; set; }
        public int TotalUsers { get; set; }
        public int TotalActiveCampaigns { get; set; }
        public int TotalActiveUsers { get; set; }
        public int TotalAmountRaised { get; set; }
        public int TotalDonors { get; set; }
        public IndexModel(ILogger<IndexModel> logger, IAdminPanelService adminPanelService)
        {
            _logger = logger;
            _adminPanelService = adminPanelService;
        }

        public void OnGet()
        {
            TotalCampaigns = _adminPanelService.GetTotalCampaigns();
            TotalUsers = _adminPanelService.GetTotalUsers();
            TotalActiveCampaigns = _adminPanelService.GetTotalActiveCampaigns();
            TotalActiveUsers = _adminPanelService.GetTotalActiveUsers();
            TotalAmountRaised = _adminPanelService.GetTotalAmountRaised();
            TotalDonors = _adminPanelService.GetTotalDonors();
        }
    }
}
