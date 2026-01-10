using Domain.Entities;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastruction.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly ApplicationDbContext _context;
        public JobRepository(ApplicationDbContext context) => _context = context;

      
        public Task UpdateAsync(Job job, CancellationToken cancellationToken = default)
        {
            _context.Jobs.Update(job);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Job job, CancellationToken cancellationToken = default)
        {
            _context.Jobs.Remove(job);
            return Task.CompletedTask;
        }

        public async Task AddAsync(AddJob job, CancellationToken cancellationToken = default)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // 1️⃣ Shto Description
                var description = new Description
                {
                    RoleDescription = job.Description.RoleDescription,
                    Requirements = job.Description.Requirements,
                    Accountability = job.Description.Accountability,
                    PreferredQualifications = job.Description.PreferredQualifications,
                    Benefits = job.Description.Benefits
                };
                await _context.Description.AddAsync(description, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                var companyId = await _context.Company
                    .Where(c => c.ID == job.CompanyID)
                    .Select(c => c.ID)
                    .FirstOrDefaultAsync(cancellationToken);

                var departamentId = await _context.Departament
                    .Where(d => d.Id == job.DepartamentId)
                    .Select(d => d.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                var jobTypeId = await _context.JobType
                    .Where(jt => jt.Id == job.JobTypeId)
                    .Select(jt => jt.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                var descriptionId = description.Id;

                var jobs = new Job
                {
                    Id = job.JobId,
                    CompanyID = companyId,
                    Title = job.Title,
                    Location = job.Location,
                    EmploymentType = job.EmploymentType,
                    MinSalary = job.MinSalary,
                    MaxSalary = job.MaxSalary,
                    PostedAt = job.PostedAt,
                    IsActive = job.IsActive,
                    DepartamentId = departamentId,
                    JobTypeId = jobTypeId,
                    DescriptionId = descriptionId
                };
                await _context.Jobs.AddAsync(jobs, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task<GetJobLById> GetJobLById(Guid GuidId, CancellationToken token)
        {
            return await _context.Jobs
            .AsNoTracking()
            .Where(j => j.IsActive && j.Id == GuidId)
            .Select(j => new GetJobLById
            {
                CompanyName = j.Company.CompanyName,
                CompanyDescription = j.Company.CompanyDescription,
                Title = j.Title,
                Location = j.Location,
                EmploymentType = j.EmploymentType,
                MinSalary = j.MinSalary,
                MaxSalary = j.MaxSalary,
                PostedAt = j.PostedAt,
                IsActive = j.IsActive,
                DepartamentiName = j.Departament.DepartamentName,
                JobTypeName = j.JobType.Name,
                RoleDescription = j.Description.RoleDescription,
                Requirements = j.Description.Requirements,
                Accountability = j.Description.Accountability,
                PreferredQualifications = j.Description.PreferredQualifications,
                Benefits = j.Description.Benefits
            })
        .FirstOrDefaultAsync(token);
        }

        public async Task<List<GetJobList>> GetJobList(CancellationToken token)
        {
            var jobs = await _context.Jobs
                .AsNoTracking() // për performancë, nuk e track-ojmë entitetin
                .Where(j => j.IsActive) // opsionale, nëse dëshiron vetëm aktive
                .Select(j => new GetJobList
                {
                    Id = j.Id,
                    Title = j.Title,
                    CompanyName = j.Company.CompanyName,
                    PostedAt = j.PostedAt,
                    DepartamentName = j.Departament.DepartamentName,
                    Location = j.Location,
                    MinSalary = j.MinSalary,
                    MaxSalary = j.MaxSalary,
                    JobTypeName = j.JobType.Name,
                    IsActive = j.IsActive
                })
                .ToListAsync(token);
            return jobs;

        }
    }
}

