using EmployeeAPI.DTO;

namespace EmployeeAPI.Service
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDTO>> GetAllEmpAsync(string? Search,int Pagenum,int Pagesize);

        Task AddAsync(CreateEmployeeDTO createEmployeeDTO);

        Task<EmployeeDTO> GetEmpByIdAsync(int id);

        Task<bool> UpdateAsync(int id, UpdateEmployeeDTO updateempDTO);

        Task<bool> DeleteAsync(int id);   
    }
}
