using AutoMapper;
using EmployeeDAL.Model.DTOs;
using EmployeeDAL.Repository;
using Practical_22.Model.Entities;

namespace EmployeeDAL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IGenericRepo<Employee> _repo;
        private readonly IMapper _mapper;
        public EmployeeService(IGenericRepo<Employee> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateEmployee(EmployeeDTO dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            await _repo.Create(employee);
            LoggingService.GetInstance().Log("Employee Created");
        }

        public async Task DeleteEmployee(int id)
        {
             await _repo.Delete(id);
            LoggingService.GetInstance().Log($"Employee Deleted with id {id}");
        }

        public async Task<object> GetEmployee(int? id)
        {
            if (id.HasValue)
            {
                return await _repo.GetById(id.Value);
            }
            return await _repo.GetAll();
        }

        public async Task UpdateEmployee(EmployeeDTO dto)
        {
            var employee = await _repo.GetById(dto.Id);
            _mapper.Map(dto,employee);
            await _repo.Update(employee);
            LoggingService.GetInstance().Log($"Employee Updated with id {dto.Id}");
        }
    }
}
