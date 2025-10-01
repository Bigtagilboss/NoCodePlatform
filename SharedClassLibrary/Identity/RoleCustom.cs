using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SharedClassLibrary.Identity;

public class RoleCustom : IdentityRole
{
    [NotMapped]
    public bool Checked { get; set; }        
}
