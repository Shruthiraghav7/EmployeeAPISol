namespace EmployeeAPI.DTO
{
    public class EmployeeDetailsResponse
    {

        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime DOJ { get; set; }

        public string Email { get; set; }
        public double Salary { get; set; }

        public string Department { get; set; }

        public string City { get; set; }


        public decimal Temperature { get; set; }

        public int Humidity { get; set; }
    }
}
