using Microsoft.AspNetCore.Mvc;
using MsCandidate.Application.Interfaces.IServices;
using MsCandidate.Domain.Entities;

namespace MsCandidate_Management.Controllers
{
    [ApiController]
    public class CandidatesController : ControllerBase
    {
        private readonly ICandidateService _service;
        public CandidatesController(ICandidateService service)
        {
            _service = service;
        }

        [HttpGet("api/GetAllCandidates")]
        public async Task<ActionResult<IEnumerable<Candidate>>> Get()
        {
            var candidates = await _service.GetAllCandidatesAsync();
            return Ok(candidates);
        }
    }
}
