using System;
using System.Windows.Forms;
using FundHopeBLL;
using FundHopeBLL.Interface;
using FundHopeDAL;
using FundHopeDAL.Interface;
namespace FundHope_Desktop_
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Set up dependencies
            string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG"; 
            IUserDataAccess userDataAccess = new UserDataAccess(connectionString);
            IUserService userService = new UserService(userDataAccess);

            // Pass the userService to LoginForm
            Application.Run(new LoginForm(userService));
        }
    }
}
