using Microsoft.AspNetCore.Identity;

namespace UserAPI.Models;

public class User : IdentityUser
{
    public string NomeCompleto { get; set; }
    public string Aniversario { get; set; }

    public DateTime CriadoEm { get; set; }

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();    

}
