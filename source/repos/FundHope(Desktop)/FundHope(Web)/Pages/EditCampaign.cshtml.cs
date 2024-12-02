using Azure.Core;
using FundHopeBLL.Interface;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class EditCampaignModel : PageModel
{
    private readonly ICampaignService _campaignService;

    public EditCampaignModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    [BindProperty]
    public BaseCampaign Campaign { get; set; }

    public IActionResult OnGet(int id)
    {
        Campaign = _campaignService.GetCampaignById(id);
        if (Campaign == null)
        {
            return NotFound();
        }
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (ModelState.IsValid)
        {
            // If the user has uploaded a new image, handle the upload
            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];
                // Logic to save the file and get its path (ensure the path matches your file structure)
                var filePath = Path.Combine("wwwroot/images", file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // Set the new picture path
                Campaign.Picture = "/images/" + file.FileName;
            }
            else
            {
                // If no file is uploaded, retain the current picture path
                var existingCampaign = _campaignService.GetCampaignById(id);
                Campaign.Picture = existingCampaign.Picture; // Keep existing picture
            }

            // Save the updated campaign details
            _campaignService.UpdateCampaign(Campaign);
            return RedirectToPage("/CampaignOwnerDetails", new { id = Campaign.Id });
        }

        return Page();
    }
}
