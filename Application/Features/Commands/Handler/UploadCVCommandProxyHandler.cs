using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Infrastruction.dbContext;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    //public class UploadCVCommandProxyHandler : IRequestHandler<UploadCVCommandProxy, Result<Guid>>
    //{
    //    private readonly IMediator _mediator;
    //    private readonly ApplicationDbContext _dbContext;

    //    public UploadCVCommandProxyHandler(IMediator mediator, ApplicationDbContext dbContext)
    //    {
    //        _mediator = mediator;
    //        _dbContext = dbContext;
    //    }

    //    public async Task<Result<Guid>> Handle(UploadCVCommandProxy request, CancellationToken cancellationToken)
    //    {
    //        // Merr user info nga databaza
    //        var user = await _dbContext.Users.FindAsync(request.UserID);
    //        if (user == null)
    //            return Result<Guid>.Failure("User not found");

    //        // Krijo UploadCVCommand të plotë
    //        var fullCommand = new UploadCVCommand(
    //            Id: Guid.NewGuid(),
    //            CandidateName: user.FirstName,
    //            Email: user.Email,
    //            Phone: user.CVFile.Phone,
    //            LinkedIn: user.CVFile.LinkedIn,
    //            Location: user.CVFile.Location,
    //            CvFile: request.CvFile,
    //            FileName: request.CvFile.FileName,
    //            FileType: request.CvFile.ContentType,
    //            UserID: user.Id,
    //            User: user,
    //            UploadedAt: DateTime.UtcNow
    //        );

    //        // Dërgo tek handler-i ekzistues për ruajtje
    //        var result = await _mediator.Send(fullCommand, cancellationToken);
    //        return result;
    //    }
    //}

}
