using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SharedClassLibrary.Identity
{
    public class UserRoleTemplate
    {
        [Key]
        public int Id { get; set; }
        
        public required string IdmPersonId { get; set; }
        public required string TemplateId { get; set; }
        
        [ForeignKey(nameof(IdmPersonId))]
        public virtual User? User { get; set; }
        
        [ForeignKey("TemplateId")]
        public virtual RoleTemplate? Template { get; set; }
        
        // Индивидуальные настройки для этого пользователя
        public virtual ICollection<UserRoleClaimOverride>? ClaimOverrides { get; set; }
    }
}