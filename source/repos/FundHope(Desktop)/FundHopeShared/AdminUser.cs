using System;

namespace FundHopeShared.User
{
    public class AdminUser : BaseUser
    {
        public override UserRole Role => UserRole.Admin;

        public void ManageCampaigns()
        {
            // Admin logic
        }
    }
}
