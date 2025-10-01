using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Identity
{
    [Table("RoleTemplates")]
    public class RoleTemplate
    {
        [Key]
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string BaseRoleId { get; set; } // Ссылка на базовую роль Identity

        [ForeignKey("BaseRoleId")]
        public virtual RoleCustom? BaseRole { get; set; }

        public virtual ICollection<RoleTemplateExt> Claims { get; set; } = new List<RoleTemplateExt>();
    }
}