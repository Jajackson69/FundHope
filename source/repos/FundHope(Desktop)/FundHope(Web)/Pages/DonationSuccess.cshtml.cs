using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FundHope_Web_.Pages
{
    public class DonationSuccessModel : PageModel
    {
        public decimal DonationAmount { get; set; }
        public string CampaignName { get; set; }
        public string CreatorName { get; set; }

        public void OnGet()
        {
            // Retrieve donation details from session
            DonationAmount = Convert.ToDecimal(HttpContext.Session.GetString("DonationAmount"));
            CampaignName = HttpContext.Session.GetString("CampaignName");
            CreatorName = HttpContext.Session.GetString("CreatorName");

            // Clear session after retrieving values
            HttpContext.Session.Remove("DonationAmount");
            HttpContext.Session.Remove("CampaignName");
            HttpContext.Session.Remove("CreatorName");
        }
    }
}
