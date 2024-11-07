using FundHopeShared;
using FundHopeShared.User;

namespace FundHopeBLL.Interface
{
    public interface IUserService
    {
        bool AuthenticateAdminUser(string username, string password);
        bool AuthenticateUser(string username, string password);
        bool RegisterUser(string username, string password, string email);
    }
}
