using EmployeeAPI.Data;
using EmployeeAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Repositories
{
    public class DeptDDRepo:IDeptDDRepo
    {
        private readonly AppDBContext _dbcontext;
        public DeptDDRepo(AppDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Department>> GetDeptDD()
        {
          return  await _dbcontext.Departments.ToListAsync();
        }
    }
}
