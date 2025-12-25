using Application.DTOs;
using Domain.ValueObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Querys.Query
{
    
public sealed record GetAllJobsQuery() : IRequest<List<GetJobList>>;
}
