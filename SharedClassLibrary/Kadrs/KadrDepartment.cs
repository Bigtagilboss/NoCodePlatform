using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace SharedClassLibrary.Kadrs;

[XmlRoot(ElementName = "classData", Namespace = "http://www.vsmpo-avisma.org/class/1002")]
[Table("kadr_department")]
public class KadrDepartment
{
    [Key, Column("department_id")]
    [XmlElement("department_id", IsNullable = true)]
    public string? DepartmentId { get; set; } 
    
    [Column("department_name")]
    [XmlElement("department_name", IsNullable = true)]
    public string? DepartmentName { get; set; } 
    
    [Column("parent_department_id")]
    [XmlElement("parent_department_id", IsNullable = true)]
    public string? ParentDepartmentId { get; set; } 
    
    [Column("organization_id")]
    [XmlElement("organization_id", IsNullable = true)]
    public string? OrganizationId { get; set; } 

    [Column("organization_name")]
    [XmlElement("organization_name", IsNullable = true)]
    public string? OrganizationName { get; set; } 

    [Column("workshop_num")]
    [XmlElement("workshop_num", IsNullable = true)]
    public string? WorkshopNum { get; set; } 

    [Column("head_employee_id")]
    public long? HeadEmployeeId { get; set; } 
    [NotMapped]
    private string? _propertyHeadEmployeeId;
    [NotMapped]
    [XmlElement("head_employee_id", IsNullable = true)]
    public string? HeadEmployeeIdString {
        get=> _propertyHeadEmployeeId;
        set{
            if(!string.IsNullOrWhiteSpace(value)){
                if(long.TryParse(value, out var valueOut)){
                    HeadEmployeeId = valueOut;
                }
            }
        }
    }

    [Column("head_employee_name")]
    [XmlElement("head_employee_name", IsNullable = true)]
    public string? HeadEmployeeName { get; set; } 

    [Column("is_structure_department")]
    public long? IsStructureDepartment { get; set; } 
    [NotMapped]
    private string? _propertyIsStructureDepartment;
    [NotMapped]
    [XmlElement("is_structure_department", IsNullable = true)]
    public string? IsStructureDepartmentString {
        get=> _propertyIsStructureDepartment;
        set{
            if(!string.IsNullOrWhiteSpace(value)){
                if(long.TryParse(value, out var valueOut)){
                    IsStructureDepartment = valueOut;
                }
            }
        }
    }

    [Column("modified_date")]
    [XmlElement("modified_date", IsNullable = true)]
    public DateTime? ModifiedDate { get; set; }  = DateTime.Now.ToUniversalTime(); 

    [Column("modified_by")]
    [XmlElement("modified_by", IsNullable = true)]
    public string? ModifiedBy { get; set; } 
    
    [NotMapped]
    private string? _porpertyDismissalDate;
    [NotMapped]
    [XmlElement("dismissal_date", IsNullable = true)]
    public string? DismissalDateText { 
        get => _porpertyDismissalDate; 
        set{
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    this.DismissalDate = DateTime.Parse(value).ToUniversalTime();
                }
                catch (FormatException)
                {
                    this.DismissalDate = null;
                }
            }
            else
            {
                this.DismissalDate = null;
            }
        } }
    [Column("dismissal_date")]        
    public DateTime? DismissalDate { get; set; } 
}
