using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Identity
{
    [Table("RoleTemplateExts")]
    public class RoleTemplateExt
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string TemplateId { get; set; }

        [ForeignKey(nameof(TemplateId))]
        public virtual RoleTemplate? RoleTemplate { get; set; }
        public int ClaimNodeId { get; set; }

        [ForeignKey(nameof(ClaimNodeId))]
        public virtual RoleClaimNode? ClaimNode { get; set; }

        public string? ParentId { get; set; }  // Ссылка на родительский элемент

        [ForeignKey(nameof(ParentId))]
        public virtual RoleTemplateExt? Parent { get; set; }

        public ICollection<RoleTemplateExt>? ChildrenExt { get; set; }
    }
}