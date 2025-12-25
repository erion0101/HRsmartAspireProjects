using Application.DTOs;
using Application.Features.Querys.Query;
using Domain.ValueObject;
using HRsmartAspireProject.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Handler
{
    public sealed class GetAllJobsQueryHandler: IRequestHandler<GetAllJobsQuery, List<GetJobList>>
    {
        private readonly IJobRepository _jobs;

        public GetAllJobsQueryHandler(IJobRepository jobs) => _jobs = jobs;

        public async Task<List<GetJobList>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
        {
            try 
            {
                var jobList = await _jobs.GetJobList(cancellationToken);
                return jobList;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving job listings", ex);
            }
        }
    }

}
