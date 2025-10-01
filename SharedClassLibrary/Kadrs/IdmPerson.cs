using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Kadrs;

[Table("idm_person")]
public class IdmPerson
{
    [Key, Column("idm_person_id")]
    public string IdmPersonId { get; set; } 
    
    [Required]
    [Column("first_name")]
    public string? FirstName { get; set; } 
    
    [Required]
    [Column("surname")]
    public string? SurName { get; set; } 
    
    [Column("patronymic")]
    public string? Patronymic { get; set; } 

    [Column("gender")]
    public string? Gender { get; set; } 
    
    [Column("kadr_person_id")]
    public long? KadrPersonId  { get; set; } 

    [Column("full_name")]
    public string? FullName { get; set; }         
    
    [Column("short_name")]
    public string? ShortName { get; set; } 
    
    [Column("is_deleted")]
    public int? IsDeleted { get; set; } 

    [Column("modified_date")]
    public DateTime? ModifiedDate { get; set; }  = DateTime.Now.ToUniversalTime(); 

    [Column("modified_by")]
    public string? ModifiedBy { get; set; } 
}
