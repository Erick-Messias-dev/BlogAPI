namespace UserAPI.Models;

public class Comment
{
    public int Id { get; set; }

    public string Texto { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    // RELACIONAMENTOS
    public string PostId { get; set; }
    public Post Post { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }
}