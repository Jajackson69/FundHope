using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using FundHopeBLL.Campaign;

public class EditCampaignModel : PageModel
{
    private readonly ICampaignService _campaignService;

    public EditCampaignModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    [BindProperty]
    public BaseCampaign Campaign { get; set; }

    [BindProperty]
    public CampaignCategory SelectedCategory { get; set; }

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
            // Handle image upload if a new image is uploaded
            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];
                var filePath = Path.Combine("wwwroot/images", file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                Campaign.Picture = "/images/" + file.FileName;
            }
            else
            {
                // Retain existing picture if no new image is uploaded
                var existingCampaign = _campaignService.GetCampaignById(id);
                Campaign.Picture = existingCampaign.Picture;
            }

            // Set the category using the selected enum value
            Campaign.Category = SelectedCategory;

            // Update the campaign
            _campaignService.UpdateCampaign(Campaign);
            return RedirectToPage("/CampaignOwnerDetails", new { id = Campaign.Id });
        }
        else if (!ModelState.IsValid)
        {
            return RedirectToPage("/CampaignOwnerDetails", new { id = Campaign.Id });
        }
        return Page();
    }
}
