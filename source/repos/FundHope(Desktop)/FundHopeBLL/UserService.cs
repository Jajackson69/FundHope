using FundHopeBLL.Interface;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.User;

namespace FundHopeBLL
{
    public class UserService : IUserService
    {
        private readonly IUserDataAccess _userDataAccess;

        public UserService(IUserDataAccess userDataAccess)
        {
            _userDataAccess = userDataAccess;
        }

        public bool AuthenticateAdminUser(string username, string password)
        {
            var user = _userDataAccess.GetUser(username, password);
            return user is AdminUser;
        }

        public bool AuthenticateUser(string username, string password)
        {
            var user = _userDataAccess.GetUser(username, password);
            return user != null; // Returns true if user exists, false otherwise
        }

        public bool RegisterUser(string username, string password, string email)
        {
            if (_userDataAccess.GetUser(username, password) != null)
            {
                return false; // User already exists
            }

            // Insert the new user into the database (UserID is auto-incremented)
            return _userDataAccess.InsertUser(username, password, email, UserRole.RegularUser);
        }
    }
}
