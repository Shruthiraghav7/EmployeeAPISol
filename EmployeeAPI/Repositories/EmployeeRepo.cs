using EmployeeAPI.Data;
using EmployeeAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Repositories
{
    public class EmployeeRepo:IEmployeeRepo
    {
        private readonly AppDBContext _dbContext;

        public EmployeeRepo(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Employee>> GetEmployeeAsync(string? Search, int Pagenum,int Pagesize)
        {
           
            var query = _dbContext.Employees
                                 .Include(x => x.Department)
                                 .AsNoTracking()
                                 .AsQueryable();
            if(!string.IsNullOrEmpty(Search))
            {
                query = query.Where(x => x.Name.Contains(Search) || x.Email.Contains(Search));
            }
            query = query.Skip((Pagenum - 1) * Pagesize)
                .Take(Pagesize);
            return await query.ToListAsync();
        }

        public async Task<Employee> GetEmpByIdAsync(int id)
        {
            

           return await _dbContext.Employees.Include(x=>x.Department)
                                      .FirstOrDefaultAsync(x=>x.Id==id);

        }

        public async Task AddAsync(Employee employee)
        {
            await _dbContext.Employees.AddAsync(employee);
        }

        public  void Delete(Employee employee)
        {
             _dbContext.Employees.Remove(employee);
        }

        public  void Update(Employee employee)
        {
            _dbContext.Employees.Update(employee);
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
