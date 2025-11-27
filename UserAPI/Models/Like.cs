namespace UserAPI.Models;

public class Like
{
    public string Id { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public string PostId { get; set; }
    public Post Post { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }
}