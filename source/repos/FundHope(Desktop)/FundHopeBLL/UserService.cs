using System;
using System.Data;
using FundHopeDAL;

namespace FundHopeBLL
{
    public class UserService
    {
        private UserDataAccess userDataAccess = new UserDataAccess();

        public bool AuthenticateUser(string username, string password)
        {
            DataTable userTable = userDataAccess.GetUser(username, password);

            if (userTable.Rows.Count > 0)
            {
                // Admin exists, valid
                int role = Convert.ToInt32(userTable.Rows[0]["Role"]);
                if (role == 1) // Admin
                {
                    return true;
                }
            }

            return false; // Not Admin Authentication failed
        }
    }
}
