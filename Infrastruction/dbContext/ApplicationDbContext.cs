using Domain.Entities;
using HRsmartAspireProject.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.dbContext
{
    public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<CVFile> CVFiles => Set<CVFile>();
        public DbSet<JobMatchResult> AIScores => Set<JobMatchResult>();
        public DbSet<RecommendedJob> RecommendedJobs => Set<RecommendedJob>();
        public DbSet<Company> Company => Set<Company>();
        public DbSet<CandidateCV> CandidateCV => Set<CandidateCV>();
        public DbSet<Departament> Departament => Set<Departament>();
        public DbSet<Description> Description => Set<Description>();
        public DbSet<JobType> JobType => Set<JobType>();
        public DbSet<JobMatchResult> JobMatchResults => Set<JobMatchResult>();
        public DbSet<MatchedSkill> MatchedSkills => Set<MatchedSkill>();
        public DbSet<MissingSkill> MissingSkills => Set<MissingSkill>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);


            modelBuilder.Entity<MatchedSkill>()
                  .HasOne(s => s.JobMatchResult)
                  .WithMany(j => j.MatchedSkills)
                  .HasForeignKey(s => s.JobMatchResultId)
                  .OnDelete(DeleteBehavior.Cascade); 

            modelBuilder.Entity<MissingSkill>()
                .HasOne(m => m.JobMatchResult)
                .WithMany(j => j.MissingSkills)
                .HasForeignKey(m => m.JobMatchResultId)
                .OnDelete(DeleteBehavior.Cascade);


            // Relations that reference ApplicationUser
            modelBuilder.Entity<Application>()
                .HasOne(a => a.User)
                .WithMany(u => u.Applications)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CVFile>()
              .HasOne(f => f.User)
              .WithOne(u => u.CVFile)
              .HasForeignKey<CVFile>(f => f.UserId)
              .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<RecommendedJob>()
                .HasOne(r => r.Candidate)
                .WithMany()
                .HasForeignKey(r => r.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Job>()
                .HasOne(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Job>()
                .HasOne(_ => _.Departament)
                .WithMany(_ => _.JobColletions)
                .HasForeignKey(_ => _.DepartamentId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Job>()
                .HasOne(_ => _.JobType)
                .WithMany()
                .HasForeignKey(_ => _.JobTypeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Job>()
                .HasOne(_ => _.Description)
                .WithMany()
                .HasForeignKey(_ => _.DescriptionId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
