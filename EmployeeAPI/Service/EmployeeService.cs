using AutoMapper;
using EmployeeAPI.DTO;
using EmployeeAPI.Model;
using EmployeeAPI.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;

namespace EmployeeAPI.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            _employeeRepo = employeeRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeDTO>> GetAllEmpAsync(string? Search, int Pagenum, int Pagesize)
        {
            var employees = await _employeeRepo.GetEmployeeAsync(Search,Pagenum,Pagesize);

            return _mapper.Map<IEnumerable<EmployeeDTO>>(employees);
        }

        public async Task<EmployeeDTO> GetEmpByIdAsync(int id)
        {
            var employee = await _employeeRepo.GetEmpByIdAsync(id);
            if (employee == null)
            {
                return null;
            }
            var empdto = new EmployeeDTO()
            {
                Name = employee.Name,
                Age = employee.Age,
                Email = employee.Email,
                DOJ = employee.DOJ,
                Salary= employee.Salary,
                Department = employee.Department.Dept_Name
            };
            
            return _mapper.Map<EmployeeDTO>(empdto);
        }
        public async Task AddAsync(CreateEmployeeDTO createEmployeeDTO)
        {
            var employee = _mapper.Map<Employee>(createEmployeeDTO);
            await _employeeRepo.AddAsync(employee);
            await _employeeRepo.SaveAsync();
        }
        public async Task<bool> UpdateAsync(int id, UpdateEmployeeDTO updateempDTO)
        {
            var employee = await _employeeRepo.GetEmpByIdAsync(id);
            if (employee == null)
            {
                return false;
            }
            employee.Name = updateempDTO.Name;
            employee.Email = updateempDTO.Email;
            employee.DOJ = updateempDTO.DOJ;
            employee.DOB = updateempDTO.DOB;
            employee.Age = updateempDTO.Age;
            employee.Dept_Id = updateempDTO.Dept_Id;

            _employeeRepo.Update(employee);
            await _employeeRepo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _employeeRepo.GetEmpByIdAsync(id);
            if (employee == null) { return false; }
            _employeeRepo.Delete(employee);
            await _employeeRepo.SaveAsync();
            return true;
        }
    }

}
