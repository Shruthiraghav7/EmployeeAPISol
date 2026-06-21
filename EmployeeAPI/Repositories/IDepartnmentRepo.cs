using EmployeeAPI.Model;

namespace EmployeeAPI.Repositories
{
    public interface IDepartnmentRepo
    {
        Task<IEnumerable<Department>> GetAllDeptAsync();
        Task<Department> GetDeptByIdAsync(int id);
        Task CreateDeptAsync(Department department);

        void Update(Department department);

        void Delete(Department department);

        Task SaveAsync();
    }
}
