using EmployeeAPI.Data;
using EmployeeAPI.DTO;
using EmployeeAPI.Filters;
using EmployeeAPI.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[ServiceFilter(typeof(LoggingActionFilter))]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly AppDBContext _context;

        private readonly IWeatherService _weatherService;
        public EmployeeController(IEmployeeService employeeService, AppDBContext context,
            IWeatherService weatherService)
        {
            _employeeService = employeeService;
            _context = context;
            _weatherService = weatherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees(string? Search,int Pagenum=1,int Pagesize=2)
        {
            var employee = await _employeeService.GetAllEmpAsync(Search,Pagenum,Pagesize);
           // var employee = _employeeService.GetAllEmpAsync().Result;
            return Ok(new
            {
                StatusCode = 200,
                Message = "employees retrived successfully",
                Data = employee
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmpById(int id)
        {
            /*var employee = await _employeeService.GetEmpByIdAsync(id);
            if (employee == null)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Employee Not Found"
                });
            }
            return Ok(new
            {
                StatusCode = 200,
                Data = employee,
                Message = "Employee Retrived Successfully"
            }
                );*/
            var emp =
                await _context.Employees
                              .FirstOrDefaultAsync(x => x.Id == id);

            if (emp == null)
                return NotFound();

            var weather =
                await _weatherService.GetWeather(emp.City);

            var response =
                new EmployeeDetailsResponse
                {
                    Name = emp.Name,
                    City = emp.City,
                    Temperature = weather.Main.Temp,
                    Humidity = weather.Main.Humidity
                };

            return Ok(response);

        }

        [HttpPost]
        public async Task<IActionResult> Createemployee(CreateEmployeeDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _employeeService.AddAsync(dto);
            return StatusCode(201, new
            {
                StatusCode = 201,
                Message = "Employee created Successfully"
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDTO dto)
        {
            var result = await _employeeService.UpdateAsync(id, dto);
            if (result == false)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Employee Not Found"
                });
            }
            return Ok(new
            {
                StatusCode = 200,
                Message = "Employee updated successfully"
            });


        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteAsync(id);
            if (result == false)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Employee Not Found"
                });
            }
            return Ok(new
            {
                StatusCode = 200,
                Message = "Employee Deleted Successfully"
            });
        }

    }
}
