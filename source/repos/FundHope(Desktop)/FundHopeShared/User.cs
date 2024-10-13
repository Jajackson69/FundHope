namespace FundHopeShared
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Role { get; set; }
    }

    public enum UserRole
    {
        Admin = 1,
        RegularUser = 2
    }
}
