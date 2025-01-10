using System;

public class UserProfile
{
    public string Username { get; set; }
    public string NewUsername { get; set; }
    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }
    public DateTime? LastUsernameChangeDate { get; set; }
    public int UsernameChangeCount { get; set; }
}
