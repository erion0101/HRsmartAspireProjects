using Application.PipelineBehaviors;
using HRsmartAspireProject.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Command
{
    public sealed record AddResultOfJobCommand
                    (Guid ApplicationId,
                     double MatchScore, 
                     string Summary, 
                     List<string> MissingSkills, 
                     List<MatchedSkillObject> MatchedSkills) : IRequest<Result<Guid>>;
}