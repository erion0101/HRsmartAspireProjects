using Application.Features.Commands.Command;
using Application.PipelineBehaviors;
using Domain.Entities;
using Domain.Interfaces;
using HRsmartAspireProject.Domain.Interfaces;
using Infrastruction.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Handler
{
    public class CreateDepartamentHandler(IDepartamentReposiotry departamentRepository, IUnitOfWork unitOfWork) 
        : IRequestHandler<CreateDepartamentCommand, Result>
    {
        private readonly IDepartamentReposiotry _departamentRepository = departamentRepository;
        private readonly IUnitOfWork _unitOfWork =unitOfWork;
        public async Task<Result> Handle(CreateDepartamentCommand request, CancellationToken cancellationToken)
        {
              var result =  _departamentRepository.AddNewDepartament(request.DepartamentName,cancellationToken);
              await _unitOfWork.SaveChangesAsync();
              return Result.Success();
        }
    }
}
