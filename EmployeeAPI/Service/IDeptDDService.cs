using EmployeeAPI.DTO;

namespace EmployeeAPI.Service
{
    public interface IDeptDDService
    {
        Task<IEnumerable<DeptDropDownDTO>> GetDeptDD();
    }
}
