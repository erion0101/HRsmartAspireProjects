using Application.Features.Querys.Query;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Handler
{
    public sealed class GetCVQueryHandler
       : IRequestHandler<GetCVQuery, CVFile?>
    {
        private readonly ICVFileRepository _cvFiles;

        public GetCVQueryHandler(ICVFileRepository cvFiles)
        {
            _cvFiles = cvFiles;
        }

        public Task<CVFile?> Handle(GetCVQuery request, CancellationToken cancellationToken) =>
            _cvFiles.GetByUserIdAsync(request.CandidateId, cancellationToken);
    }

}
