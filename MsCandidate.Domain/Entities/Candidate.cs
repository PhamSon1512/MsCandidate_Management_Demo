namespace MsCandidate.Domain.Entities
{
    public class Candidate
    {
        public Guid? CandidateId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CandidateSource { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? RecruitmentCampaign { get; set; }
        public string? AppliedPosition { get; set; }
        public string? JobPost { get; set; }
        public string? RecruitmentStage { get; set; }
        public string? Rating { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string? EducationLevel { get; set; }
        public string? EducationPlace { get; set; }
        public string? Major { get; set; }
        public string? NearestWorkplace { get; set; }
        public string? Recruiter { get; set; }
        public string? Department { get; set; }
        public string? PersonaFit { get; set; }
        public string? Region { get; set; }
        public string? Referrer { get; set; }
        public string? IntakeInfo { get; set; }
        public string? PotentialPool { get; set; }
    }
}
