using FundHopeBLL.Interface;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Collections.Generic;
using FundHopeShared.Campaign;

namespace FundHope_Web_.Pages
{
    public class CampaignsModel : PageModel
    {
        private readonly ICampaignService _campaignService;

        public CampaignsModel(ICampaignService campaignService)
        {
            _campaignService = campaignService;
            NewCampaign = new ConcreteCampaign();
        }

        [BindProperty]
        public ConcreteCampaign NewCampaign { get; set; }

        [BindProperty]
        public IFormFile ImageFile { get; set; }

        [BindProperty]
        public int SelectedCategoryId { get; set; }  

        public List<Category> Categories { get; set; } = new List<Category>();

        public List<BaseCampaign> Campaigns { get; set; } = new List<BaseCampaign>();

        public void OnGet()
        {
           
            Categories = _campaignService.GetCategories();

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

          
            var selectedCategory = Categories.Find(c => c.CategoryId == SelectedCategoryId);
            if (selectedCategory != null)
            {
                NewCampaign.Category = selectedCategory;
            }
            else
            {

                ModelState.AddModelError("SelectedCategoryId", "Invalid category selected.");
                return Page();
            }


            _campaignService.CreateCampaign(NewCampaign);  
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            var campaign = _campaignService.GetCampaignById(id);
            if (campaign?.UserName == HttpContext.Session.GetString("Username"))
            {
                _campaignService.DeleteCampaign(id);
            }
            return RedirectToPage();
        }
    }
}
