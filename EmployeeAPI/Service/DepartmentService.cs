using AutoMapper;
using EmployeeAPI.DTO;
using EmployeeAPI.Model;
using EmployeeAPI.Repositories;

namespace EmployeeAPI.Service
{
    public class DepartmentService:IDepartmentService
    {
        private readonly IDepartnmentRepo _deptRpo;
        private readonly IMapper _mapper;
        public DepartmentService(IDepartnmentRepo deptRepo,IMapper mapper)
        {
            _deptRpo = deptRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DepartmentDTO>> GetAllDeptAsync()
        {
           var depts= await _deptRpo.GetAllDeptAsync();
           return  _mapper.Map<IEnumerable<DepartmentDTO>>(depts);
        }

        public async Task<DepartmentDTO> GetDeptByIdAsync(int id)
        {
            var dept =await  _deptRpo.GetDeptByIdAsync(id);
            if(dept==null)
            {
                return null;
            }
            return _mapper.Map<DepartmentDTO>(dept);
        }

        public async Task CreateDeptAsync(CreateDepartmentDTO dto)
        {
            var res=_mapper.Map<Department>(dto);
            await _deptRpo.CreateDeptAsync(res);
            await _deptRpo.SaveAsync();
        }

        public async Task<bool> UpdateDept(int id, UpdateDepartmentDTO dto)
        {
            _mapper.Map<UpdateDepartmentDTO>(dto);
            var dept = await _deptRpo.GetDeptByIdAsync(id);
            if(dept==null)
            {
                return false;
            }
            dept.Dept_Name = dto.Dept_Name;
            _deptRpo.Update(dept);
            await _deptRpo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteDept(int id)
        {
            var dept = await _deptRpo.GetDeptByIdAsync(id);
            if(dept==null)
            {
                return false;
            }
            _deptRpo.Delete(dept);
            await _deptRpo.SaveAsync();
            return true;
        }
    }
}
