using EmployeeAPI.DTO;

namespace EmployeeAPI.Service
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDTO>> GetAllDeptAsync();
        Task<DepartmentDTO> GetDeptByIdAsync(int id);

        Task CreateDeptAsync(CreateDepartmentDTO dto);

        Task<bool> UpdateDept(int id, UpdateDepartmentDTO dto);

        Task<bool> DeleteDept(int id);
    }
}