using System;
using System.Collections.Generic;
using System.Data;
using FundHopeDAL.User;
using FundHopeShared;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;

namespace FundHopeBLL.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userDataAccess;

        public UserService(IUserRepository userDataAccess)
        {
            _userDataAccess = userDataAccess;
        }

        // method to log in on desktop
        public bool AuthenticateAdminUser(string username, string password)
        {
            var user = _userDataAccess.GetUser(username, password);
            if (user != null)
            {
                return true;
            }
            return false; // Returns true if user exists
        }

        // method to log in on web
        public bool AuthenticateUser(string username, string password)
        {
            var user = _userDataAccess.GetUser(username, password);
            return user is RegularUser; // Only regular users can log in on web
        }

        // method to register on web
        public bool RegisterUser(string username, string password, string email)
        {
            // check if the user already exists
            if (_userDataAccess.GetUser(username, password) != null)
            {
                return false;
            }

            // Register a new regular user
            return _userDataAccess.InsertUser(username, password, email, new RegularRole());
        }

        // CRUD operations for regular users

        public DataTable GetAllRegularUsers()
        {
            return _userDataAccess.GetAllRegularUsers();
        }

        public DataTable GetAllDeletedRegularUsers()
        {
            return _userDataAccess.GetAllDeletedRegularUsers();
        }

        public bool UpdateRegularUser(RegularUser user)
        {
            return _userDataAccess.UpdateRegularUser(user);
        }

        public void DeleteRegularUser(int userId, string deletionReason)
        {
            // check if there is a logged-in user
            if (LoggedInUser.UserID == 0)
            {
                throw new Exception("No user is logged in.");
            }

            _userDataAccess.DeleteRegularUser(userId, deletionReason, LoggedInUser.UserID);
        }

        public string GetUsernameById(int userId)
        {
            return _userDataAccess.GetUsernameById(userId);
        }

        public BaseUser GetUserById(int userId)
        {  return _userDataAccess.GetUserById(userId);}

    }
}
