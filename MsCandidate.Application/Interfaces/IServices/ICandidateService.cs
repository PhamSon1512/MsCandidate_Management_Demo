using MsCandidate.Domain.Entities;

namespace MsCandidate.Application.Interfaces.IServices
{
    public interface ICandidateService
    {
        Task<IEnumerable<Candidate>> GetAllCandidatesAsync();
    }
}
