using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Identity;

[Table("AspNetRoleClaimsState")]
public class RoleClaimsState
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? RoleId { get; set; }
    public string? RoleName { get; set; }
    public string? PathExt { get; set; }
    public long? ClaimId { get; set; }
    public string? IdmPersonId { get; set; }
    public bool State { get; set; }
}
