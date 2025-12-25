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

            var uploadsRoot = Path.Combine("storage", "cv");
            Directory.CreateDirectory(uploadsRoot);

            var fileId = Guid.NewGuid();
            var extension = Path.GetExtension(request.FileName);
            var storedFileName = $"{fileId}{extension}";
            var path = Path.Combine(uploadsRoot, storedFileName);

            byte[] fileBytes;
            using (var memoryStream = new MemoryStream())
            {
                await request.CvFile.CopyToAsync(memoryStream, cancellationToken);
                fileBytes = memoryStream.ToArray();
            }

            var entity = new CVFile
            {
                Id = fileId,
                Location = request.Location,
                CvFile = fileBytes,
                FileName = request.FileName,
                FileType = request.FileType,
                UserId = request.UserID,
                UploadedAt = DateTime.UtcNow
            };

            await _cvFiles.AddOrUpdateAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(entity.Id);
        }

     
    }
}
