using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MsCandidate.Domain.Entities;
using MySqlConnector;

namespace MsCandidate.Infrastructure.Persistence
{
    #region DbContext using Dapper Connection
    //public class ApplicationDbContext
    //{
    //    private readonly string _connectionString;
    //    public ApplicationDbContext(IConfiguration configuration)
    //    {
    //        _connectionString = configuration.GetConnectionString("DefaultConnection");
    //    }
    //    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
    //}
    #endregion

    #region EF Context using EF Core
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Candidate> Candidates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Candidate>(entity =>
            {
                entity.ToTable("candidate");
                entity.HasKey(e => e.CandidateId);
                entity.Property(e => e.CandidateId)
                    .HasColumnName("candidate_id")
                    .HasColumnType("char(36)")
                    .IsRequired();
                entity.Property(e => e.FullName)
                    .HasColumnName("full_name")
                    .HasMaxLength(255);
                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(255);
                entity.Property(e => e.PhoneNumber)
                    .HasColumnName("phone_number")
                    .HasMaxLength(20);
                entity.Property(e => e.CandidateSource)
                    .HasColumnName("candidate_source");
                entity.Property(e => e.RecruitmentCampaign)
                    .HasColumnName("recruitment_campaign");
                entity.Property(e => e.AppliedPosition)
                    .HasColumnName("applied_position");
                entity.Property(e => e.JobPost)
                    .HasColumnName("job_post");
                entity.Property(e => e.RecruitmentStage)
                    .HasColumnName("recruitment_stage");
                entity.Property(e => e.Rating)
                    .HasColumnName("rating");
                entity.Property(e => e.AppliedDate)
                    .HasColumnName("applied_date");
                entity.Property(e => e.EducationLevel)
                    .HasColumnName("education_level");
                entity.Property(e => e.EducationPlace)
                    .HasColumnName("education_place");
                entity.Property(e => e.Major)
                    .HasColumnName("major");
                entity.Property(e => e.NearestWorkplace)
                    .HasColumnName("nearest_workplace");
                entity.Property(e => e.Recruiter)
                    .HasColumnName("recruiter");
                entity.Property(e => e.Department)
                    .HasColumnName("department");
                entity.Property(e => e.PersonaFit)
                    .HasColumnName("persona_fit");
                entity.Property(e => e.Region)
                    .HasColumnName("region");
                entity.Property(e => e.Referrer)
                    .HasColumnName("referrer");
                entity.Property(e => e.IntakeInfo)
                    .HasColumnName("intake_info");
                entity.Property(e => e.PotentialPool)
                    .HasColumnName("potential_pool");
            });
        }
        #endregion
    }
}
