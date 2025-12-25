using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record AuthResult(
    bool Success,
    string? Message,
    string? AccessToken,
    string? RefreshToken
);
}
