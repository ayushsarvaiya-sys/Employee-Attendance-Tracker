using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Repositories.Interfaces;
using Backend.Services.Interfaces;

namespace Backend.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IPolicyRepository _policyRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository repository, IPolicyRepository policyRepository, IMapper mapper)
        {
            _repository = repository;
            _policyRepository = policyRepository;
            _mapper = mapper;
        }

        public async Task<List<EmployeeGetDto>> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();
            return _mapper.Map<List<EmployeeGetDto>>(employees);
        }

        public async Task<EmployeeGetDto> CreateAsync(EmployeeCreateDto dto)
        {
            // Validate policy exists
            var policy = await _policyRepository.GetByIdAsync(dto.PolicyId);
            if (policy == null)
                throw new KeyNotFoundException("Policy not found");

            // Check if email already exists
            var existingEmployee = await _repository.GetByEmailAsync(dto.Email ?? string.Empty);
            if (existingEmployee != null)
                throw new InvalidOperationException("Employee email already exists");

            var employee = _mapper.Map<Employees>(dto);
            employee.IsDeleted = false;

            var created = await _repository.CreateAsync(employee);
            return _mapper.Map<EmployeeGetDto>(created);
        }
    }
}
