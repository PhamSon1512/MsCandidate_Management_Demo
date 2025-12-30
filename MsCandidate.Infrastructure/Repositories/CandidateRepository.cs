using Dapper;
using Microsoft.EntityFrameworkCore;
using MsCandidate.Application.Interfaces.IRepositories;
using MsCandidate.Domain.Entities;
using MsCandidate.Infrastructure.Persistence;

namespace MsCandidate.Infrastructure.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly ApplicationDbContext _context;
        public CandidateRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #region Dapper Implementation
        //public async Task<IEnumerable<Candidate>> GetAllAsync()
        //{
        //    var query = "SELECT * FROM candidate";
        //    using var connection = _context.CreateConnection();
        //    return await connection.QueryAsync<Candidate>(query);
        //}
        #endregion

        #region EF Core Implementation
        public async Task<IEnumerable<Candidate>> GetAllAsync()
        {
            return await _context.Candidates.ToListAsync();
        }
        #endregion
    }
}
