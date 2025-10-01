using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace SharedClassLibrary.Kadrs;

[XmlRoot("classData")]
[Table("kadr_employee")]
public class KadrEmployee
{
    [Column(name: "employee_id", Order = 0)]
    public long? EmployeeId { get; set; } 
    [NotMapped]
    private string? _propertyEmployeeId;
    [NotMapped]
    [XmlElement("employee_id", IsNullable = true )]
    public string? EmployeeIdString { get=>_propertyEmployeeId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                EmployeeId = valueOut;
            }                
        }
    } }

    [Column(name: "person_id", Order = 1)]
    public long? PersonId { get; set; } 
    [NotMapped]
    private string? _propertyPersonId;
    [NotMapped]
    [XmlElement("person_id", IsNullable = true )]
    public string? PersonIdString { get=>_propertyPersonId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                PersonId = valueOut;
            }                
        }
    } }
    
    [Column("first_name")]
    [XmlElement("name", IsNullable = true )]
    public string? FirstName { get; set; } 
    
    [Column("surname")]
    [XmlElement("surname", IsNullable = true )]
    public string? Surname { get; set; } 
    
    [Column("patronymic")]
    [XmlElement("patronymic", IsNullable = true )]
    public string? Patronymic { get; set; } 
    
    [Column("short_name")]
    [XmlElement("short_name", IsNullable = true )]
    public string? ShortName { get; set; } 
    
    [Column("full_name")]
    [XmlElement("fullname", IsNullable = true )]
    public string? FullName { get; set; } 
    
    [Column("employee_number")]
    [XmlElement("employee_number", IsNullable = true )]
    public string? EmployeeNumber { get; set; } 
    
    [Column("organization_id")]
    public  long? OrganizationId { get; set; } 
    [NotMapped]
    private string? _propertyOrganizationId;
    [NotMapped]
    [XmlElement("organization_id", IsNullable = true )]
    public string? OrganizationIdString { get=>_propertyOrganizationId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                OrganizationId = valueOut;
            }                
        }
    } }

    [Column("organization_name")]
    [XmlElement("organization_name", IsNullable = true )]
    public  string? OrganizationName { get; set; } 
    
    [Column("orgstructure_id")]
    public  long? OrgstructureId { get; set; } 
    [NotMapped]
    private string? _propertyOrgstructureId;
    [NotMapped]
    [XmlElement("orgstructure_id", IsNullable = true )]
    public string? OrgstructureIdString { get=>_propertyOrgstructureId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                OrgstructureId = valueOut;
            }                
        }
    } }
            
    [Column("department_id")]
    [XmlElement("department_id", IsNullable = true )]
    public string? DepartmentId { get; set; } 
    
    [Column("department_name")]
    [XmlElement("department_name", IsNullable = true )]
    public string? DepartmentName { get; set; } 
    
    [Column("department_nom")]
    [XmlElement("department_nom", IsNullable = true )]
    public string? DepartmentNom { get; set; } 

    [Column("workshop_num")]
    [XmlElement("workshop_num", IsNullable = true )]
    public  string? WorkshopNum { get; set; } 
            
    [Column("position_id")]
    public  long? PositionId { get; set; } 
    [NotMapped]
    private string? _propertyPositionId;
    [NotMapped]
    [XmlElement("position_id", IsNullable = true )]
    public string? PositionIdString { get=>_propertyPositionId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                PositionId = valueOut;
            }                
        }
    } }
    
    [Column("position_name")]
    [XmlElement("position_jobtitle_name", IsNullable = true )]
    public  string? PositionName { get; set; } 
            
    [Column("place_of_work_id")]
    public  long? PlaceOfWorkId { get; set; } 
    [NotMapped]
    private string? _propertyPlaceOfWorkId;
    [NotMapped]
    [XmlElement("place_of_work_id", IsNullable = true )]
    public string? PlaceOfWorkIdString { get=>_propertyPlaceOfWorkId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                PlaceOfWorkId = valueOut;
            }                
        }
    } }
    
    [Column("place_of_work_name")]
    [XmlElement("place_of_work_name", IsNullable = true )]
    public  string? PlaceOfWorkName { get; set; } 
    
    [NotMapped]
    private string? _propertyEmploymentDate;
    
    [NotMapped]
    [XmlElement("employment_date", IsNullable = true )]
    public string? EmploymentDateText { 
        get => _propertyEmploymentDate; 
        set{
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    this.EmploymentDate = DateTime.Parse(value).ToUniversalTime();
                }
                catch (FormatException)
                {
                    this.EmploymentDate = null;
                }
            }
            else
            {
                this.EmploymentDate = null;
            }
        } 
    }

    [Column("employment_date")]
    public DateTime? EmploymentDate { get; set; } 
    
    [NotMapped]
    private string? _propertyDismissalDate;

    [NotMapped]
    [XmlElement("dismissal_date", IsNullable = true )]
    public string? DismissalDateText { 
        get => _propertyDismissalDate; 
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
        } 
    }

    [Column("dismissal_date")]
    public DateTime? DismissalDate { get; set; } 
    
    [Column("employment_type")]
    [XmlElement("employment_type", IsNullable = true )]
    public string? EmploymentType { get; set; } 
            
    [Column("category_id")]
    public  long? CategoryId { get; set; } 
    [NotMapped]
    private string? _propertyCategoryId;
    [NotMapped]
    [XmlElement("category_id", IsNullable = true )]
    public string? CategoryIdString { get=>_propertyCategoryId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                CategoryId = valueOut;
            }                
        }
    } }
    
    [Column("category_name")]
    [XmlElement("category", IsNullable = true )]
    public  string? CategoryName { get; set; } 
    
    [Column("qualification_category")]
    [XmlElement("qualification_category", IsNullable = true )]
    public  string? QualificationCategory { get; set; } 

    [Column("long_vacation")]
    public  long? LongVacation { get; set; } 
    [NotMapped]
    private string? _propertyLongVacation;
    [NotMapped]
    [XmlElement("long_vacation", IsNullable = true )]
    public string? LongVacationString { get=>_propertyLongVacation; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                LongVacation = valueOut;
            }                
        }
    } }
    
    [NotMapped]
    private string? _propertyLockDate;

    [NotMapped]
    [XmlElement("lock_date", IsNullable = true )]
    public string? LockDateText { 
        get => _propertyLockDate; 
        set{
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    this.LockDate = DateTime.Parse(value).ToUniversalTime();
                }
                catch (FormatException)
                {
                    this.LockDate = null;
                }
            }
            else
            {
                this.LockDate = null;
            }
        } 
    }

    [Column("lock_date")]        
    public DateTime? LockDate { get; set; } 
    
    [NotMapped]
    private string? _propertyLastChangeDate;

    [NotMapped]
    [XmlElement("lastchange_date", IsNullable = true )]
    public string? LastChangeDateText { 
        get => _propertyLastChangeDate; 
        set{
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    this.LastChangeDate = DateTime.Parse(value).ToUniversalTime();
                }
                catch (FormatException)
                {
                    this.LastChangeDate = null;
                }
            }
            else
            {
                this.LastChangeDate = null;
            }
        } 
    }
    
    [Column("last_change_date")]
    public DateTime? LastChangeDate { get; set; } 

    [Column("phone_internal")]
    public  string? PhoneInternal { get; set; } 

    [Column("phone_korp")]
    public  string? PhoneKorp { get; set; } 

    [Column("email")]
    public  string? EMail { get; set; } 

    [Column("head_person_id")]
    public  long? HeadPersonId { get; set; } 
    [NotMapped]
    private string? _propertyHeadPersonId;
    [NotMapped]
    [XmlElement("head_person_id", IsNullable = true )]
    public string? HeadPersonIdString { get=>_propertyHeadPersonId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                HeadPersonId = valueOut;
            }                
        }
    } }
    
    [Column("main_head_person_id")]
    public  long? MainHeadPersonId { get; set; } 
    [NotMapped]
    private string? _propertyMainHeadPersonId;
    [NotMapped]
    [XmlElement("main_head_person_id", IsNullable = true )]
    public string? MainHeadPersonIdString { get=>_propertyMainHeadPersonId; set{
        if(!string.IsNullOrWhiteSpace(value)){
            if(long.TryParse(value, out var valueOut)){
                MainHeadPersonId = valueOut;
            }                
        }
    } }

    [Column("modified_date")]
    [XmlElement("modified_date", IsNullable = true )]
    public DateTime? ModifiedDate { get; set; }  = DateTime.Now.ToUniversalTime();

    [Column("modified_by")]
    [XmlElement("modified_by", IsNullable = true )]
    public string? ModifiedBy { get; set; }
    
    [NotMapped]
    private List<ContactInfo>? _propertyContactInfo;

    [NotMapped]
    [XmlArray("contactinfo", IsNullable = true )]
    [XmlArrayItem("contactinfo_line", Type = typeof(ContactInfo))]
    public List<ContactInfo>? ContactInfo { get; set; }
}

public class ContactInfo{
    [XmlElement("kind", IsNullable = true )]
    public string? Kind { get; set; }
    [XmlElement("type", IsNullable = true )]
    public string? Type { get; set; }
    [XmlElement("value", IsNullable = true )]
    public string? Value { get; set;}
}


