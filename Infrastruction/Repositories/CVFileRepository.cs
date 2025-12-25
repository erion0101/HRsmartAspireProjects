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
    public class CVFileRepository : ICVFileRepository
    {
        private readonly ApplicationDbContext _context;
        public CVFileRepository(ApplicationDbContext context) => _context = context;

        public Task<CVFile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
            _context.CVFiles.FirstOrDefaultAsync(f => f.UserId == userId, cancellationToken);

        public async Task AddOrUpdateAsync(CVFile file, CancellationToken cancellationToken = default)
        {
            var existing = await GetByUserIdAsync(file.UserId, cancellationToken);
            if (existing is null)
            {
                await _context.CVFiles.AddAsync(file, cancellationToken);
            }
            else
            {
                existing.Location = file.Location;
                existing.FileName = file.FileName;
                existing.CvFile = file.CvFile;
                existing.FileType = file.FileType;
                existing.UploadedAt = DateTime.Now;
            }
        }
    }

}
