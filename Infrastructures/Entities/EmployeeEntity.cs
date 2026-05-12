using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CS_DB_Exercise.Infrastructures.Entities;



[Table("employee")]
public class EmployeeEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    [Column("name")]
    public string? Name { get; set; }
    [Column("dept_id")]
    public int DeptId { get; set; }

    public override string ToString()
    {
        return $"従業員Id:{Id} ,名前:{Name} , 部署番号:{DeptId}";
    }

}