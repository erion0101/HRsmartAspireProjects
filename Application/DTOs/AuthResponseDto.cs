using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public sealed record AuthResponseDto(
        string Token,
        DateTime ExpiresAt,
        string Role,
        string FullName);

}
