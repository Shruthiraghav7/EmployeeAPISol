using EmployeeAPI.DTO;
using EmployeeAPI.Model;
using EmployeeAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : Controller
    {

        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDept()
        {
            var depts = await _departmentService.GetAllDeptAsync();
            return Ok(new
            {
                StatusCode = 200,
                Data = depts
            });
            }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeptById(int id)
        {
          var res= await _departmentService.GetDeptByIdAsync(id);
            if(res==null)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Data not found"
                });
            }
            return Ok(new
            {
                StatusCode = 200,
                Messaage = "Data retrived successfully",
                Data = res
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentDTO dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _departmentService.CreateDeptAsync(dto);
            return StatusCode(201,new
            {
                Message="Data Saved Successfully"
            });
           
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateDept(int id, UpdateDepartmentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var dept = await _departmentService.UpdateDept(id, dto);
            if (dept == false)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Data Not Found"
                });
            }
            return Ok( new
            {
                StatusCode = 200,
                Message = "Data Updated Successfully"
            });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var dept = await _departmentService.DeleteDept(id);
            if(dept==false)
            {
                return NotFound(new
                {
                    StatusCode = 404,
                    Message = "Data Not found"
                });
            }
            return Ok(new
            {
                sttauscode = 200,
                Message = "Data deleted Successfully"
            });

        }
    }
}
