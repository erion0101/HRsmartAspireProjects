using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public sealed record JobDetailDto(
     Guid Id,
     string Title,
     Guid DepartmentId,
     string Location,
     string EmploymentType,
     Description Description);
}
