using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SharedClassLibrary.Identity
{
    public class UserRoleClaimOverride
    {
        [Key]
        public int Id { get; set; }
        
        public required int UserRoleTemplateId { get; set; }
        public required string RoleTemplateExtId { get; set; }
        public required string ClaimType { get; set; }
        public required string ClaimValue { get; set; }
        public bool IsEnabled { get; set; } = true; // false = явно отключено
        
        [ForeignKey(nameof(UserRoleTemplateId))]
        public virtual UserRoleTemplate? UserRoleTemplate { get; set; }        
        
        [ForeignKey(nameof(RoleTemplateExtId))]
        public virtual RoleTemplateExt? RoleTemplateExt { get; set; }        

        [NotMapped]
        public bool DromDelete { get; set; } = false; 
    }
}