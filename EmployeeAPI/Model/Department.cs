using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Model
{
    public class Department
    {
        [Key]
        public int Dept_Id {  get; set; }
        [Required]
        public string Dept_Name { get; set; }

        public ICollection<Employee> Employees { get; set; }    
    }
}
