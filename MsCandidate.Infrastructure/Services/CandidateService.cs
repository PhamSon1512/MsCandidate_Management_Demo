using MsCandidate.Application.Interfaces.IRepositories;
using MsCandidate.Application.Interfaces.IServices;
using MsCandidate.Domain.Entities;

namespace MsCandidate.Infrastructure.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _repository;
        public CandidateService(ICandidateRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Candidate>> GetAllCandidatesAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
