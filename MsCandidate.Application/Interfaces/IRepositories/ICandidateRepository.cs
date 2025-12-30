using MsCandidate.Domain.Entities;

namespace MsCandidate.Application.Interfaces.IRepositories
{
    public interface ICandidateRepository
    {
        Task<IEnumerable<Candidate>> GetAllAsync();
    }
}
