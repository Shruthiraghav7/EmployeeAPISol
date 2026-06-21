using EmployeeAPI.Model;

namespace EmployeeAPI.Repositories
{
    public interface IEmployeeRepo
    {
        Task<IEnumerable<Employee>> GetEmployeeAsync(string? Name,int Pagenum,int Pagesize);
        Task<Employee> GetEmpByIdAsync(int id);
        Task AddAsync(Employee employee);
        void Update(Employee employee);
        void Delete(Employee employee);
        Task SaveAsync();
    }
}
