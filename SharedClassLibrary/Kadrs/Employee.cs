using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedClassLibrary.Kadrs;

[Table("employee_array")]
public class Employee
{
    [Key, Column("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column("person_id")]
    public string? PersonId { get; set; }

    [Required]
    [Column("employee_id")]
    public string? EmployeeId { get; set; }

    [Required]
    [Column("first_name")]
    public string? FirstName { get; set; }

    [Required]
    [Column("surname")]
    public string? SurName { get; set; }

    [Column("patronymic")]
    public string? Patronymic { get; set; }

    [Column("employee_number")]
    public string? EmployeeNumber { get; set; }

    [Column("position_name")]
    public string? PositionName { get; set; }

    [Column("workshop_num")]
    public string? WorkshopNum { get; set; }

    [Column("kadr_employee_id")]
    public long? KadrEmployeeId { get; set; }

    [Column("date_create")]
    public DateTime? DateCreate { get; set; } = DateTime.Now.ToUniversalTime();

    [Column("actual")]
    public bool Actual { get; set; }

    [NotMapped]
    public string? FullName => $"{SurName} {FirstName} {Patronymic}";
}
