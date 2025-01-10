using System.Collections.Generic;
using System.Data;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;

namespace FundHopeBLL.User
{
    public interface IUserService
    {
        bool AuthenticateAdminUser(string username, string password);
        bool AuthenticateUser(string username, string password);
        bool RegisterUser(string username, string password, string email);

        // CRUD operations for regular users
        DataTable GetAllRegularUsers();
        DataTable GetAllDeletedRegularUsers();
        bool UpdateRegularUser(RegularUser user);
        void DeleteRegularUser(int userId, string deletionReason);
        string GetUsernameById(int userId);
        BaseUser GetUserById(int userId);
    }
}
