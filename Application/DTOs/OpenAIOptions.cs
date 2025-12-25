using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class OpenAIOptions
    {
        public string ApiKey { get; set; } = string.Empty; // API key should be loaded from configuration (appsettings.json or environment variables)
        public string Model { get; set; } = "gpt-4.1-mini";
    }

}
