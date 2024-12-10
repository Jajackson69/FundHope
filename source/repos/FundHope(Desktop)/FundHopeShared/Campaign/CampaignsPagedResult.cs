using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace FundHopeShared.Campaign
{
    public class CampaignsPagedResult
    {
        public DataTable Campaigns { get; set; }
        public int TotalCount { get; set; }
    }
}
