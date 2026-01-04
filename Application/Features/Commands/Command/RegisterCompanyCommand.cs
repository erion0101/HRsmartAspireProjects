using Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Commands.Command
{
    public record RegisterCompanyCommand(
        string Email,
        string Password,
        string CompanyName,
        string CompanyWebURL,
        string CompanyAdress,
        int CompanyPostCode,
        string CompanyDescription
    ) : IRequest<AuthResult>;
}
