using Application.DTOs;
using Application.Features.Commands.Command;
using Application.Features.Querys.Query;
using HRsmartAspireProject.Domain.Entities;
using HRsmartAspireProject.ApiService.DTOs;
using HRsmartAspireProject.ApiService.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRsmartAspireProject.ApiService.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPythonCvService _pythonCvService;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(
            IMediator mediator,
            IPythonCvService pythonCvService,
            ILogger<ApplicationsController> logger)
        {
            _mediator = mediator;
            _pythonCvService = pythonCvService;
            _logger = logger;
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> HasUserApplied(Guid UserId,Guid JobId,CancellationToken token)
        {
            var query = new HasUserAppliedQuery(UserId, JobId);
            var result = await _mediator.Send(query, token);
            return Ok(result);
        }
        [HttpPost]
        [Route("[action]")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Applys(JobApplicationCommand commands, CancellationToken token)
        {
            try
            {
                // 1. Check if CV exists before creating application
                var cvQuery = new GetCVQuery(commands.UserId);
                var cvFile = await _mediator.Send(cvQuery, token);
                
                if (cvFile == null || cvFile.CvFile == null || cvFile.CvFile.Length == 0)
                {
                    _logger.LogWarning($"No CV file found for user {commands.UserId}, application cannot be created");
                    return BadRequest(new { 
                        Success = false, 
                        Message = "Ju duhet të keni ngarkuar një CV për të aplikuar për këtë punë. Ju lutem shkoni te profili juaj dhe ngarkoni CV-në tuaj." 
                    });
                }

                // 2. Get job details
                var jobQuery = new GetJobByIdQuery(commands.JobId);
                var job = await _mediator.Send(jobQuery, token);
                
                if (job == null)
                {
                    _logger.LogWarning($"Job with ID {commands.JobId} not found");
                    return BadRequest(new { 
                        Success = false, 
                        Message = "Puna që po kërkoni të aplikoni nuk u gjet." 
                    });
                }

                // 3. Prepare request for Python service (DO THIS BEFORE CREATING APPLICATION)
                var pythonRequest = new CvPythonMatchRequest
                {
                    CompanyDescription = job.CompanyDescription,
                    Title = job.Title,
                    DepartamentiName = job.DepartamentiName,
                    JobTypeName = job.JobTypeName,
                    RoleDescription = job.RoleDescription,
                    Requirements = job.Requirements,
                    Accountability = job.Accountability,
                    PreferredQualifications = job.PreferredQualifications,
                    Benefits = job.Benefits,
                    Cv = new CvPythonFilePayload
                    {
                        CvFile = cvFile.CvFile,
                        FileName = cvFile.FileName,
                        FileType = cvFile.FileType
                    }
                };

                // 4. Call Python service for AI analysis FIRST (REQUIRED)
                CvPythonMatchResponse pythonResponse;
                try
                {
                    _logger.LogInformation($"Calling Python service for AI analysis - Job: {job.Title}, CV: {cvFile.FileName}");
                    pythonResponse = await _pythonCvService.MatchCvWithJobAsync(pythonRequest, token);
                    
                    // Validate AI response
                    if (pythonResponse == null)
                    {
                        _logger.LogError("Python service returned null response");
                        return StatusCode(502, new { 
                            Success = false, 
                            Message = "Servisi i analizës AI nuk u përgjigj siç duhet. Ju lutem provoni përsëri më vonë." 
                        });
                    }

                    // Validate that we have valid AI results
                    // MatchScore should be between 0 and 100, but must be > 0 for valid analysis
                    // Summary must not be null/empty
                    if (pythonResponse.MatchScore < 0 || pythonResponse.MatchScore > 100)
                    {
                        _logger.LogWarning($"Python service returned invalid MatchScore: {pythonResponse.MatchScore} (expected 0-100)");
                        return StatusCode(502, new { 
                            Success = false, 
                            Message = $"Rezultati i analizës AI nuk është i vlefshëm (score i pavlefshëm: {pythonResponse.MatchScore}). Ju lutem provoni përsëri më vonë." 
                        });
                    }

                    // CRITICAL: MatchScore must be > 0 - if it's 0.0, the analysis didn't work properly
                    if (pythonResponse.MatchScore <= 0.0)
                    {
                        _logger.LogError($"Python service returned MatchScore = 0.0, which indicates analysis failed. Summary: {pythonResponse.Summary?.Substring(0, Math.Min(100, pythonResponse.Summary?.Length ?? 0))}...");
                        return StatusCode(502, new { 
                            Success = false, 
                            Message = "Analiza AI dështoi (score = 0%). Ju lutem sigurohuni që CV-ja juaj përmban tekst të lexueshëm dhe provoni përsëri më vonë." 
                        });
                    }

                    if (string.IsNullOrWhiteSpace(pythonResponse.Summary))
                    {
                        _logger.LogError($"Python service returned null or empty Summary. MatchScore: {pythonResponse.MatchScore}");
                        return StatusCode(502, new { 
                            Success = false, 
                            Message = "Rezultati i analizës AI nuk është i vlefshëm (summary është bosh). Ju lutem provoni përsëri më vonë." 
                        });
                    }

                    _logger.LogInformation($"Python service returned valid AI analysis - MatchScore: {pythonResponse.MatchScore}%, Summary length: {pythonResponse.Summary.Length}, MatchedSkills: {pythonResponse.MatchedSkills?.Count ?? 0}, MissingSkills: {pythonResponse.MissingSkills?.Count ?? 0}");
                }
                catch (TaskCanceledException ex) when (ex.CancellationToken.IsCancellationRequested)
                {
                    _logger.LogError(ex, $"Timeout calling Python service for user {commands.UserId} and job {commands.JobId} after 15 minutes");
                    return StatusCode(504, new { 
                        Success = false, 
                        Message = "Servisi i analizës AI po merr shumë kohë për t'u përgjigjur (timeout pas 15 minutave). Ju lutem provoni përsëri më vonë ose kontaktoni administratorin." 
                    });
                }
                catch (OperationCanceledException ex)
                {
                    _logger.LogError(ex, $"Operation cancelled while calling Python service for user {commands.UserId} and job {commands.JobId}");
                    return StatusCode(504, new { 
                        Success = false, 
                        Message = "Operacioni u anulua gjatë analizës AI. Ju lutem provoni përsëri më vonë." 
                    });
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, $"HTTP error calling Python service for user {commands.UserId} and job {commands.JobId}");
                    return StatusCode(502, new { 
                        Success = false, 
                        Message = "Servisi i analizës AI nuk është i disponueshëm. Ju lutem provoni përsëri më vonë." 
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error calling Python service for user {commands.UserId} and job {commands.JobId}");
                    return StatusCode(502, new { 
                        Success = false, 
                        Message = "Ndodhi një gabim gjatë analizës AI. Ju lutem provoni përsëri më vonë." 
                    });
                }

                // 5. Create the application ONLY after successful AI analysis
                var result = await _mediator.Send(commands, token);
                if (!result.IsSuccess)
                {
                    _logger.LogError($"Failed to create application for user {commands.UserId} and job {commands.JobId}: {result.Error}");
                    return BadRequest(result);
                }

                var applicationId = result.Value;
                _logger.LogInformation($"Application created successfully with ID: {applicationId}");

                // 6. Save AI analysis result to database (REQUIRED - application was created, so AI result must be saved)
                var addResultCommand = new AddResultOfJobCommand(
                    applicationId,
                    pythonResponse.MatchScore,
                    pythonResponse.Summary ?? string.Empty,
                    pythonResponse.MissingSkills ?? new List<string>(),
                    pythonResponse.MatchedSkills?.Select(ms => new MatchedSkillObject
                    {
                        Skill = ms.Skill,
                        Confidence = ms.Confidence
                    }).ToList() ?? new List<MatchedSkillObject>()
                );

                var saveResult = await _mediator.Send(addResultCommand, token);
                if (!saveResult.IsSuccess)
                {
                    // This is critical - application was created but AI result failed to save
                    // We should log this and potentially rollback, but for now just log
                    _logger.LogError($"CRITICAL: Failed to save AI analysis result for application {applicationId}: {saveResult.Error}");
                    // Note: Application is already created, so we return success but log the error
                    // In production, consider using a transaction or background job to retry
                    return StatusCode(500, new { 
                        Success = false, 
                        Message = "Aplikacioni u krijua por rezultati i analizës AI nuk u ruajt. Ju lutem kontaktoni administratorin." 
                    });
                }

                _logger.LogInformation($"AI analysis result saved successfully for application {applicationId} - Score: {pythonResponse.MatchScore}%");
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log error and return error response
                _logger.LogError(ex, $"Unexpected error processing job application for user {commands.UserId} and job {commands.JobId}");
                return StatusCode(500, new { 
                    Success = false, 
                    Message = "Ndodhi një gabim gjatë procesimit të aplikacionit. Ju lutem provoni përsëri." 
                });
            }
        }

        //[HttpPost("jobs/{jobId:guid}/apply")]
        //[Authorize(Roles = "Candidate")]
        //public async Task<IActionResult> Apply(Guid jobId)
        //{
        //    var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        //    var cmd = new ApplyToJobCommand(jobId, userId);
        //    var result = await _mediator.Send(cmd);
        //    return Ok(result);
        //}

        [HttpGet("applications/job/{jobId:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IEnumerable<ApplicationDto>> GetForJob(Guid jobId)
            => await _mediator.Send(new GetCandidatesForJobQuery(jobId));

        [HttpGet("applications/candidate/{userId:guid}")]
        [Authorize]
        public async Task<IEnumerable<ApplicationDto>> GetForCandidate(Guid userId)
            => await _mediator.Send(new GetApplicationsForCandidateQuery(userId));

        [HttpDelete("{applicationId:guid}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> DeleteApplication(Guid applicationId)
        {
            var command = new DeleteApplicationCommand(applicationId);
            var result = await _mediator.Send(command);
            if (result)
                return Ok(new { Success = true, Message = "Application deleted successfully" });
            return BadRequest(new { Success = false, Message = "Failed to delete application" });
        }
    }

}
