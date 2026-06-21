using EmployeeAPI.Data;
using EmployeeAPI.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;

namespace EmployeeAPI.Repositories
{
    public class DepartmentRepo:IDepartnmentRepo
    {
        private readonly AppDBContext _dbcontext;
        public DepartmentRepo(AppDBContext dBContext)
        {
            _dbcontext = dBContext;
        }
        public async Task<IEnumerable<Department>> GetAllDeptAsync()
        {
          return  await _dbcontext.Departments.ToListAsync();
        }

        public async Task<Department> GetDeptByIdAsync(int id)
        {
            return await _dbcontext.Departments.FindAsync(id);
        }

        public async Task CreateDeptAsync(Department department)
        {
            await _dbcontext.Departments.AddAsync(department);
        }

        public void Update(Department department)
        {
            _dbcontext.Departments.Update(department);
        }

        public void Delete(Department department)
        {
            _dbcontext.Departments.Remove(department);
        }

        public async Task SaveAsync()
        {
            await _dbcontext.SaveChangesAsync();
        }
    }
}
