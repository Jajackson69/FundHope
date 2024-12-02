using FundHopeBLL.Interface;
using FundHopeShared;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using FundHopeShared.Campaign;

namespace FundHope_Web_.Pages
{
    public class CampaignsModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public CampaignsModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
            NewCampaign = new BaseCampaign(); 
        }

        [BindProperty]
        public BaseCampaign NewCampaign { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        [BindProperty]
        public CampaignCategory SelectedCategory { get; set; } 

        public List<BaseCampaign> Campaigns { get; set; } = new List<BaseCampaign>();

        public void OnGet()
        {
            var username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                Campaigns = _campaignService.GetUserCampaigns(username); // loads campaigns for the logged-in user
            }
        }

        // Handle the form submission for creating a new campaign
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Handle the image upload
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

            // Set the category using the selected enum value
            NewCampaign.Category = SelectedCategory;
            _campaignService.CreateCampaign(NewCampaign);
            return RedirectToPage();
        }

        // Handle the campaign deletion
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
