using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeShared
{
    public class FamilyCampaign : BaseCampaign
    {
        public override string GetCategoryName() => Category.Name;
    }
}
