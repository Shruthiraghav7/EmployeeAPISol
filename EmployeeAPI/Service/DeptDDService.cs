using AutoMapper;
using EmployeeAPI.DTO;
using EmployeeAPI.Repositories;

namespace EmployeeAPI.Service
{
    public class DeptDDService:IDeptDDService
    {
        private readonly IDeptDDRepo _deptddrepo;
        private readonly IMapper _mapper;

        public DeptDDService(IDeptDDRepo deptddrepo,IMapper mapper)
        {
            _deptddrepo = deptddrepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DeptDropDownDTO>> GetDeptDD()
        {
            var depts = await _deptddrepo.GetDeptDD();
          return  _mapper.Map<IEnumerable<DeptDropDownDTO>>(depts);
        }
    }
}
