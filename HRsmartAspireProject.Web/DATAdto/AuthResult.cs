namespace HRsmartAspireProject.Web.DATAdto
{
    // Remove JsonPropertyName attributes - we'll use case-insensitive deserialization
    // ASP.NET Core APIs return PascalCase by default (Success, AccessToken)
    public class AuthResult
    {
        public bool Success { get; set; }

        public string? Message { get; set; }

        public string? AccessToken { get; set; }

        public string? RefreshToken { get; set; }
    }
}
