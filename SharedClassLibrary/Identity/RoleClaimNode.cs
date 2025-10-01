using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;


namespace SharedClassLibrary.Identity;

[Table("RoleClaimNodes")]
public class RoleClaimNode
{
    public int Id { get; set; }
    public string ClaimType { get; set; }
    public string ClaimValue { get; set; }
    public int? ParentId { get; set; }

    [ForeignKey("ParentId")]
    public virtual RoleClaimNode? Parent { get; set; }

    [InverseProperty("Parent")]
    public virtual ICollection<RoleClaimNode>? Children { get; set; }

    [NotMapped]
    public bool HasChildren { get; set; }
    [NotMapped]
    public bool IsSelected { get; set; } = false;
    [NotMapped]
    public bool Checked { get; set; } = false;

    public override bool Equals(object obj)
    {
        if (obj is not RoleClaimNode other) return false;
        
        // Сравниваем по ClaimType и ClaimValue, так как это основные идентификаторы
        return ClaimType == other.ClaimType && ClaimValue == other.ClaimValue;
    }

    public override int GetHashCode()
    {
        // Используем HashCode.Combine для генерации хэш-кода
        return HashCode.Combine(ClaimType, ClaimValue);
    }

    // Можно добавить операторы для удобства
    public static bool operator ==(RoleClaimNode left, RoleClaimNode right) => Equals(left, right);
    public static bool operator !=(RoleClaimNode left, RoleClaimNode right) => !Equals(left, right);

}
