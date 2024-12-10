using FundHopeBLL.Interface;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;

public class CampaignsListModel : PageModel
{
    private readonly ICampaignService _campaignService;

    public List<BaseCampaign> Campaigns { get; set; }
    public int TotalCampaigns { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 10;

    public CampaignsListModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    public IActionResult OnGet()
    {
        TotalCampaigns = _campaignService.GetCampaignsCount();
        TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);
        Campaigns = _campaignService.GetPagedCampaigns(1, PageSize);
        return Page();
    }

    public JsonResult OnGetCampaigns(int pageNumber)
    {
        if (pageNumber > TotalPages)
        {
            return new JsonResult(new { campaigns = new List<BaseCampaign>() });
        }

        var campaigns = _campaignService.GetPagedCampaigns(pageNumber, PageSize);
        return new JsonResult(new { campaigns });
    }
}
