public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public class UserItemInteraction
{
    public int UserId { get; set; }
    public int ItemId { get; set; }
    public int Rating { get; set; }
}
