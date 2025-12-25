using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public sealed record ApplicationDto(
            Guid Id,
            Guid UserId,
            Guid JobId,
            DateTime AppliedAt,
            string Status,
            double? OverallScore);
}
