using System.Collections.Generic;
using System.Data;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;

namespace FundHopeDAL.User
{
    public interface IUserRepository
    {

        BaseUser GetUser(string username, string password);
        bool InsertUser(string username, string password, string email, UserRole role);

        // CRUD operations for regular users
        DataTable GetAllRegularUsers();
        DataTable GetAllDeletedRegularUsers();
        bool UpdateRegularUser(RegularUser user);
        void DeleteRegularUser(int userId, string deletionReason, int deletedBy);
        string GetUsernameById(int userId);
        BaseUser GetUserById(int userId);

    }
}
