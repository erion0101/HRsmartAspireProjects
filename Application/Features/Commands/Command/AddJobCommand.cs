using Application.DTOs;
using Application.PipelineBehaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Command
{
    public record AddJobCommand(
        string Title,
        string Location,
        string EmploymentType,
        decimal MinSalary,
        decimal MaxSalary,
        DateTime PostedAt,
        bool IsActive,
        Guid CompanyID,
        Guid DepartamentId,
        Guid JobTypeId,
        DescriptionDto Description
    ) : IRequest<Result<Guid>>;
}
