using EmployeeAPI.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeptDDController : Controller
    {
        private readonly IDeptDDService _deptDDService;

        public DeptDDController(IDeptDDService deptDDService)
        {
            _deptDDService = deptDDService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDeptDD()
        {
            var dept= await _deptDDService.GetDeptDD();
            return Ok(
                new
                {
                    StatusCode = 200,
                    Message = "Data Retrived Successfully",
                    Data=dept
                });
        }
    }
}
