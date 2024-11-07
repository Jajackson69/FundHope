using FundHopeShared;
using FundHopeShared.User;

namespace FundHopeDAL.Interface
{
    public interface IUserDataAccess
    {
        BaseUser GetUser(string username, string password);
        bool InsertUser(string username, string password, string email, UserRole role);
    }
}
