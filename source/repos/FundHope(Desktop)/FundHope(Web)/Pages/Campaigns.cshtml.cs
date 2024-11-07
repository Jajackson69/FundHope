using FundHopeBLL.Interface;
using FundHopeShared;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Collections.Generic;

namespace FundHope_Web_.Pages
{
    public class CampaignsModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public CampaignsModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
            NewCampaign = new ConcreteCampaign(); // Instantiate the concrete class
        }

        [BindProperty]
        public ConcreteCampaign NewCampaign { get; set; } // Use ConcreteCampaign

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        [BindProperty]
        public string SelectedCategory { get; set; }

        public List<string> Categories { get; set; } = new List<string>
        {
            "Animals",
            "Health",
            "Family",
            "City" // Add other categories as needed
        };

        public List<BaseCampaign> Campaigns { get; set; } = new List<BaseCampaign>();

        public void OnGet()
        {
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                Campaigns = _campaignService.GetUserCampaigns(username);
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (ImageFile != null)
            {
                var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }

                var filePath = Path.Combine(uploadsDir, Path.GetFileName(ImageFile.FileName));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                NewCampaign.Picture = "/uploads/" + Path.GetFileName(ImageFile.FileName);
            }

            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                NewCampaign.UserName = username;
            }

            NewCampaign.Category = new Category { Name = SelectedCategory }; // Set the selected category
            _campaignService.CreateCampaign(NewCampaign);
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            var campaign = _campaignService.GetCampaignById(id);
            if (campaign?.UserName == HttpContext.Session.GetString("Username")) // Check ownership
            {
                _campaignService.DeleteCampaign(id);
            }
            return RedirectToPage();
        }
    }
}
