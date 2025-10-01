using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Identity;

[Table("UserTokens")]
public class UserToken
{
    public string IdmPersonId { get; set; }
    public string TokenHash { get; set; }
    public string ApplicationId { get; set; }
    public DateTime DateEnd { get; set; }
    
    [ForeignKey(nameof(IdmPersonId))]
    public User? UserData { get; set; }
}
