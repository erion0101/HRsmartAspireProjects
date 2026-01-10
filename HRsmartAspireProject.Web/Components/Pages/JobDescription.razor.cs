using HRsmartAspireProject.Web.DATAdto;
using HRsmartAspireProject.Web.Services.IService;
using HRsmartAspireProject.Web.Services.Service;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace HRsmartAspireProject.Web.Components.Pages
{
    public partial class JobDescription : ComponentBase
    {
        [Parameter]
        public Guid Id { get; set; }
        [Inject]
        private IJobService jobService { get; set; }
        [Inject]
        private IApplicationService _applicationService { get; set; }
        [Inject]
        private NavigationManager _navigationManager { get; set; }
        [Inject]
        private AuthenticationStateProvider AuthenticationStateProvider { get; set; }
        private Guid _userId;
        private bool _hasApplied;
        private bool _isAuthenticated;
        private bool _isApplying;

        private string _buttonText = "Apply";
        private string? _errorMessage;
        public GetJobDTO GetJobbyId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            GetJobbyId = await jobService.GetJobById(Id);
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            _isAuthenticated = user.Identity?.IsAuthenticated == true;

            if (_isAuthenticated)
            {
                _userId = Guid.Parse(
                    user.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                _hasApplied = await _applicationService
                    .HasUserApplied(_userId, Id);
            }
            //var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            //var user = authState.User;

            //_isAuthenticated = user.Identity?.IsAuthenticated == true;
            //if (_isAuthenticated)
            //{
            //    _userId = Guid.Parse(
            //        user.FindFirst(ClaimTypes.NameIdentifier)!.Value
            //    );

            //    _hasApplied = await _applicationService.HasUserApplied(_userId,Id);
            //}
        }
        public async Task ApplyToJob()
        {
            if (!_isAuthenticated)
            {
                var returnUrl = Uri.EscapeDataString(_navigationManager.Uri);
                _navigationManager.NavigateTo($"/login?returnUrl={returnUrl}");
                return;
            }

            _errorMessage = null;
            _isApplying = true;
            _buttonText = "Applying...";
            StateHasChanged();

            try
            {
                await _applicationService.ApplyForJob(new JobApplicationDTO
                {
                    JobId = Id,
                    UserId = _userId
                });

                _hasApplied = true;
                _isApplying = false;
                _buttonText = "Apply";
            }
            catch (InvalidOperationException ex)
            {
                _errorMessage = ex.Message;
                _isApplying = false;
                _buttonText = "Apply";
                
                // Auto-hide error message after 5 seconds
                _ = Task.Delay(5000).ContinueWith(_ =>
                {
                    _errorMessage = null;
                    InvokeAsync(StateHasChanged);
                });
            }
            catch (Exception ex)
            {
                _errorMessage = $"Gabim gjatë aplikimit: {ex.Message}";
                _isApplying = false;
                _buttonText = "Apply";
                
                // Auto-hide error message after 5 seconds
                _ = Task.Delay(5000).ContinueWith(_ =>
                {
                    _errorMessage = null;
                    InvokeAsync(StateHasChanged);
                });
            }
            finally
            {
                StateHasChanged();
            }
            //var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            //var user = authState.User;

            //if (user.Identity?.IsAuthenticated != true)
            //{
            //    var returnUrl = Uri.EscapeDataString(_navigationManager.Uri);
            //    _navigationManager.NavigateTo($"/login?returnUrl={returnUrl}");
            //    return;
            //}

            //var userId = Guid.Parse(
            //    user.FindFirst(ClaimTypes.NameIdentifier)!.Value
            //);

            //var job = new JobApplicationDTO
            //{
            //    JobId = Id,
            //    UserId = userId
            //};

            //await _applicationService.ApplyForJob(job);
            //_hasApplied = true;
            //  _navigationManager.NavigateTo("/");

        }
    }
}
