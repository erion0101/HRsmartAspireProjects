using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public sealed class UploadCVCommandHandler
    : IRequestHandler<UploadCVCommand, Result<Guid>>
    {
        private readonly ICVFileRepository _cvFiles;
        private readonly IUnitOfWork _uow;

        public UploadCVCommandHandler(ICVFileRepository cvFiles, IUnitOfWork uow)
        {
            _cvFiles = cvFiles;
            _uow = uow;
        }

        public async Task<Result<Guid>> Handle(UploadCVCommand request, CancellationToken cancellationToken)
        {
            if (request.CvFile is null || request.CvFile.Length == 0)
                return Result<Guid>.Failure("File not found.");

            var fileId = Guid.NewGuid();

            // Read file into byte array (store as bit in database)
            byte[] fileBytes;
            using (var memoryStream = new MemoryStream())
            {
                await request.CvFile.CopyToAsync(memoryStream, cancellationToken);
                fileBytes = memoryStream.ToArray();
            }

            // Create CVFile entity with all required fields
            var entity = new CVFile
            {
                Id = fileId,
                CvFile = fileBytes, // Store file as byte array (bit) in database
                FileName = request.FileName, // Store file name
                FileType = request.FileType, // Store file type (e.g., ".pdf", ".docx")
                UserId = request.UserID, // Store logged in user's ID
                UploadedAt = DateTime.UtcNow // Store upload timestamp
            };

            await _cvFiles.AddOrUpdateAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(entity.Id);
        }

     
    }
}
