using MediatR;
using Application.PipelineBehaviors;
using Microsoft.AspNetCore.Http;
using System;
using HRsmartAspireProject.Domain.Entities;
using Domain.Entities;

namespace Application.Features.Commands.Command
{
    public record UploadCVCommand(
      string Location,
      string FileName,
      string FileType,
      Guid UserID,
      DateTime UploadedAt,
      IFormFile CvFile
  ) : IRequest<Result<Guid>>;


}
