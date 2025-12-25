using Application.DTOs;
using Application.Services.IServices;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using System.Data;
using System.Text;
using System.Text.Json;

namespace Application.Services.Service
{
    public class OpenAIAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAIOptions _options;

        public OpenAIAIService(HttpClient httpClient, IOptions<OpenAIOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        private async Task<string> CallOpenAiAsync(string prompt, CancellationToken cancellationToken)
        {
            var chat = new ChatClient(model: _options.Model, apiKey: _options.ApiKey);
            var messages = new List<ChatMessage>
            {
                new UserChatMessage(prompt)
            };  
            var result = await chat.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            var completion = result.Value;
            return completion.Content[0].Text;

        }

        private string BuildAnalysisPrompt(string cvText, string jobDescription)
        {
            // Build a prompt instructing the model to return the exact JSON schema requested.
            return $"You are an AI assistant that scores CVs against job descriptions. " +
                   $"Return ONLY valid JSON with this structure: {{ \"overall_score\": number, \"skills\": {{ \"match_percentage\": number, \"matched_skills\": string[], \"missing_skills\": string[] }}, \"experience_score\": number, \"education_score\": number, \"summary\": string, \"recommendation\": string }}. " +
                   $"JOB DESCRIPTION:\\n{jobDescription}\\nCV:\\n{cvText}";
        }

        private string BuildRecommendationPrompt(
            string cvText,
            IEnumerable<(Guid JobId, string Title, string Description)> jobs)
        {
            var jobsArray = jobs
                .Select(j => new { id = j.JobId, title = j.Title, description = j.Description })
                .ToArray();

            var jobsJson = JsonSerializer.Serialize(jobsArray);

            return $"You are an AI assistant that recommends jobs to candidates. " +
                   $"Using the candidate CV and list of jobs (as JSON), return ONLY valid JSON with this structure: " +
                   $"{{ \"recommended_jobs\": [ {{ \"job_id\": string, \"title\": string, \"overall_fit\": number, \"skills_matched\": string[], \"skills_missing\": string[], \"reason\": string }} ] }}. " +
                   $"Make sure job_id matches the provided ids. " +
                   $"CV:\\n{cvText}\\nJOBS JSON:\\n{jobsJson}";
        }

        public async Task<AiAnalysisResult> AnalyzeCvAsync(byte[] cvFilePath, string jobDescription, CancellationToken cancellationToken = default)
        {
            var cv = Encoding.UTF8.GetString(cvFilePath);
            var cvText = await File.ReadAllTextAsync(cv, cancellationToken);
            var prompt = BuildAnalysisPrompt(cvText, jobDescription);
            var json = await CallOpenAiAsync(prompt, cancellationToken);
            return JsonSerializer.Deserialize<AiAnalysisResult>(json)!;
        }

        public async Task<AiRecommendationsResult> GetRecommendedJobsAsync(byte[] cvFilePath, IEnumerable<(Guid JobId, string Title, string Description)> jobs, CancellationToken cancellationToken = default)
        {
            var cv = Encoding.UTF8.GetString(cvFilePath);
            var cvText = await File.ReadAllTextAsync(cv, cancellationToken);
            var prompt = BuildRecommendationPrompt(cvText, jobs);
            var json = await CallOpenAiAsync(prompt, cancellationToken);
            return JsonSerializer.Deserialize<AiRecommendationsResult>(json)!;
        }
    }
}
