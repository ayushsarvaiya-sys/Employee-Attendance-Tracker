using AutoMapper;
using Backend.DTOs;
using Backend.Repositories.Interfaces;
using Backend.Services.Interfaces;

namespace Backend.Services.Implementations
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _repository;
        private readonly IMapper _mapper;

        public PolicyService(IPolicyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<PolicyGetDto>> GetAllAsync()
        {
            var policies = await _repository.GetAllAsync();
            return _mapper.Map<List<PolicyGetDto>>(policies);
        }

        public async Task<PolicyGetDto> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid policy ID");

            var policy = await _repository.GetByIdAsync(id);
            if (policy == null)
                throw new KeyNotFoundException("Policy not found");

            return _mapper.Map<PolicyGetDto>(policy);
        }
    }
}
