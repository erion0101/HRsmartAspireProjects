using System.Net.Http.Json;
using System.Text;
using HRsmartAspireProject.ApiService.DTOs;
using HRsmartAspireProject.ApiService.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRsmartAspireProject.ApiService.Contollers;

[Route("api/cv-job")]
[ApiController]
public sealed class CvJobMatchController : ControllerBase
{
    private readonly IPythonCvService _pythonCvService;
    private readonly ILogger<CvJobMatchController> _logger;

    public CvJobMatchController(IPythonCvService pythonCvService, ILogger<CvJobMatchController> logger)
    {
        _pythonCvService = pythonCvService;
        _logger = logger;
    }

    /// <summary>
    /// Analyze a candidate's CV against a job description.
    /// Sends the request to the Python FastAPI service for AI-powered matching analysis.
    /// 
    /// IMPORTANT: The cvFile field must be a base64-encoded string, not a file upload.
    /// Convert your PDF/DOCX file to base64 before sending in the JSON request.
    /// 
    /// For file uploads, use POST /api/cv-job/match/upload instead.
    /// </summary>
    /// <param name="request">Job description and CV file data (cvFile must be base64-encoded string)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Match score, keywords, and analysis summary</returns>
    /// <remarks>
    /// Example request:
    /// {
    ///   "title": "Senior Developer",
    ///   "requirements": "Python, FastAPI",
    ///   "cv": {
    ///     "cvFile": "JVBERi0xLjQKJeLjz9MKMy...", // base64-encoded PDF/DOCX
    ///     "fileName": "resume.pdf",
    ///     "fileType": ".pdf"
    ///   }
    /// }
    /// </remarks>
    [HttpPost("match")]
    [ProducesResponseType(typeof(CvPythonMatchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<CvPythonMatchResponse>> Match([FromBody] CvPythonMatchRequest request, CancellationToken ct)
    {
        if (request.Cv?.CvFile == null || request.Cv.CvFile.Length == 0)
        {
            return BadRequest(new { error = "CV file is required and cannot be empty." });
        }

        try
        {
            var result = await _pythonCvService.MatchCvWithJobAsync(request, ct);
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Python CV matching service");
            return StatusCode(502, new { error = $"Failed to connect to Python service: {ex.Message}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Python CV matching service");
            return StatusCode(500, new { error = "Internal server error while processing CV match request." });
        }
    }

    /// <summary>
    /// Test endpoint that returns an example AI analysis result without calling the Python service.
    /// Useful for testing the API structure and response format.
    /// </summary>
    [HttpGet("test/example-result")]
    [ProducesResponseType(typeof(CvPythonMatchResponse), StatusCodes.Status200OK)]
    public ActionResult<CvPythonMatchResponse> GetExampleResult()
    {
        return Ok(new CvPythonMatchResponse
        {
            MatchScore = 82.3,
            // FIX 2: MatchedSkills now contains structured objects with confidence scores
            MatchedSkills = new List<MatchedSkillDto>
            {
                new MatchedSkillDto { Skill = "ASP.NET Core", Confidence = 0.92 },
                new MatchedSkillDto { Skill = "Blazor", Confidence = 0.87 },
                new MatchedSkillDto { Skill = "SQL", Confidence = 0.78 },
                new MatchedSkillDto { Skill = "Git", Confidence = 0.75 },
                new MatchedSkillDto { Skill = "C#", Confidence = 0.82 }
            },
            // FIX 1: MissingSkills now only contains CORE TECH_SKILLS (filtered)
            MissingSkills = new List<string>
            {
                "kubernetes",
                "aws",
                "microservices architecture"
            },
            Summary = "Strong match (82.3%). Candidate demonstrates excellent ASP.NET Core and Blazor skills " +
                     "with solid SQL and Git experience. Good understanding of C# development. " +
                     "Areas for improvement: Kubernetes orchestration, AWS cloud services, and microservices architecture patterns."
        });
    }

    /// <summary>
    /// Test endpoint that calls the Python service's example result endpoint.
    /// Useful for verifying the connection to the Python service is working.
    /// </summary>
    /// <summary>
    /// Test endpoint that calls the Python service's example result endpoint.
    /// Useful for verifying the connection to the Python service is working.
    /// </summary>
    [HttpGet("test/python-service")]
    [ProducesResponseType(typeof(CvPythonMatchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<CvPythonMatchResponse>> TestPythonService(CancellationToken ct)
    {
        try
        {
            var result = await _pythonCvService.GetExampleResultAsync(ct);
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error testing Python CV service connection");
            return StatusCode(502, new { error = $"Failed to connect to Python service: {ex.Message}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing Python CV service connection");
            return StatusCode(502, new { error = "Failed to connect to cv-python-service. Ensure the service is running." });
        }
    }

    /// <summary>
    /// Analyze a candidate's CV against a job description using file upload.
    /// Accepts a file from the desktop/file system via multipart/form-data.
    /// Uses the same pattern as CvController.Upload for consistency.
    /// </summary>
    /// <param name="request">Request containing job description fields and CV file</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Match score, keywords, and analysis summary</returns>
    /// <remarks>
    /// Upload a CV file (PDF, DOCX, or DOC) along with job description fields.
    /// The file will be analyzed against the job requirements using AI-powered matching.
    /// 
    /// Example: Upload a PDF resume and provide job requirements to get a match score.
    /// </remarks>
    [HttpPost("match/upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(CvPythonMatchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<CvPythonMatchResponse>> MatchWithFileUpload(
        [FromForm] CvJobMatchUploadRequest request,
        CancellationToken ct = default)
    {
        // Validate file upload (same validation as CvController.Upload)
        if (request.CvFile == null || request.CvFile.Length == 0)
        {
            return BadRequest("Invalid file.");
        }

        try
        {
            // Read file into byte array (same pattern as UploadCVCommandHandler)
            byte[] fileBytes;
            using (var memoryStream = new MemoryStream())
            {
                await request.CvFile.CopyToAsync(memoryStream, ct);
                fileBytes = memoryStream.ToArray();
            }

            // Get file extension (same pattern as UploadCVCommandHandler)
            var fileExtension = Path.GetExtension(request.CvFile.FileName)?.ToLowerInvariant();

            _logger.LogInformation(
                "Processing file upload - Job: {JobTitle}, CV: {FileName} ({FileSize} bytes, Type: {FileType})",
                request.Title ?? "Unknown",
                request.CvFile.FileName,
                fileBytes.Length,
                fileExtension
            );

            // Create request object for Python service
            var pythonRequest = new CvPythonMatchRequest
            {
                CompanyDescription = request.CompanyDescription,
                Title = request.Title,
                DepartamentiName = request.DepartamentiName,
                JobTypeName = request.JobTypeName,
                RoleDescription = request.RoleDescription,
                Requirements = request.Requirements,
                Accountability = request.Accountability,
                PreferredQualifications = request.PreferredQualifications,
                Benefits = request.Benefits,
                Cv = new CvPythonFilePayload
                {
                    CvFile = fileBytes,
                    FileName = request.CvFile.FileName,
                    FileType = fileExtension
                }
            };

            // Call Python service using the service
            var result = await _pythonCvService.MatchCvWithJobAsync(pythonRequest, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing file upload and calling Python CV matching service");
            return StatusCode(500, new { error = "Internal server error while processing CV match request." });
        }
    }
}


