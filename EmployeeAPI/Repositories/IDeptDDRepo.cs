using EmployeeAPI.Model;

namespace EmployeeAPI.Repositories
{
    public interface IDeptDDRepo
    {
        Task<IEnumerable<Department>> GetDeptDD();
    }
}
