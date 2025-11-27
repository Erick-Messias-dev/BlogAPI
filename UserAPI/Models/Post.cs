namespace UserAPI.Models;

public class Post
{
    public string Id { get; set; }
    public string Conteudo { get; set; }
    public string ImagemUrl { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    //Relacionamentos

    public string UserId { get; set; }
    public User User { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
}