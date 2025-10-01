using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Kadrs;

[Table("idm_employee")]
public class IdmEmployee
{
    [Key, Column("person_empl_id")]
    public long? PersonEmplId { get; set; } 
    
    [Column("idm_employee_id")]
    public string IdmEmployeeId { get; set; } 
    
    [Column("idm_person_id")]
    public string IdmPersonId { get; set; } 
    
    [Column("organization_name")]
    public  string? OrganisationName { get; set; } 

    [Column("organization_id")]
    public  string? OrganisationId { get; set; } 

    [Column("position_name")]
    public  string? PositionName { get; set; } 


    [Column("workshop_num")]
    public  string? WorkshopNum { get; set; } 

    [Column("dept_num")]
    public  string? DeptNum { get; set; } 

    [Column("employee_name")]
    public  string? EmployeeName { get; set; } 

    [Column("employee_num")]
    public  string? EmployeeNum { get; set; } 
    
    [Column("kadr_employee_id")]
    public long? KadrEmployeeId  { get; set; } 
    
    [Column("is_deleted")]
    public int? IsDeleted { get; set; } 
    
    [Column("is_active")]
    public int? IsActive { get; set; } 

    [Column("modified_date")]
    public DateTime? ModifiedDate { get; set; }  = DateTime.Now.ToUniversalTime(); 

    [Column("modified_by")]
    public string? ModifiedBy { get; set; } 

    [ForeignKey(nameof(IdmPersonId))]
    public IdmPerson? IdmPerson { get; set; }
}
