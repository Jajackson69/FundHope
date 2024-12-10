using FundHopeBLL.Interface;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

public class CampaignsListModel : PageModel
{
    private readonly ICampaignService _campaignService;

    public List<BaseCampaign> Campaigns { get; set; }
    public int TotalCampaigns { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 4;
    public int PageNumber { get; set; } = 1;

    public CampaignsListModel(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    public IActionResult OnGet(int pageNumber = 1)
    {
        if (pageNumber < 1)
        {
            pageNumber = 1;
        }

        PageNumber = pageNumber;
        TotalCampaigns = _campaignService.GetCampaignsCount();
        TotalPages = (int)Math.Ceiling((double)TotalCampaigns / PageSize);

        Campaigns = _campaignService.GetPagedCampaigns(PageNumber, PageSize);

        if (PageNumber > TotalPages && TotalPages > 0)
        {
            return RedirectToPage("/CampaignsList", new { pageNumber = TotalPages });
        }

        return Page();
    }
}
