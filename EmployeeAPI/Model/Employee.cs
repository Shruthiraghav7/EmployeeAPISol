using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics.Contracts;

namespace EmployeeAPI.Model
{
    [Index(nameof(Email), IsUnique =true)]
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Range(18,80,ErrorMessage ="Age should be greater than 18")]
        public int Age {  get; set; }

        [Required]
        public DateTime DOJ { get; set; } = DateTime.Now;

        public string Email { get; set; }

        public double Salary { get; set; }

        [Required]
        public int Dept_Id { get; set; }

        [ForeignKey("Dept_Id")]
        public Department Department { get; set; }

        public string City { get; set; }







    }
}
