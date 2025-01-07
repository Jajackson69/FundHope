using System;

namespace FundHopeDAL
{
    public static class ConnectionStringProvider
    {
        public static string GetConnectionString()
        {
            try
            {
                return "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving connection string: {ex.Message}");
                throw new Exception("An error occurred while retrieving the connection string.", ex);
            }
        }
    }
}
