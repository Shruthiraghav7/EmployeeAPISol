namespace EmployeeAPI.DTO
{
    public class CreateEmployeeDTO
    {

        public string Name { get; set; }

        public DateTime DOB { get; set; }
        public int Age { get; set; }
        public DateTime DOJ { get; set; }

        public string Email { get; set; }

        public int  Dept_Id { get; set; }

    }
}
