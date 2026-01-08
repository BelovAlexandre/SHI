using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.Default
{
    public partial class EmailRN
    {
        private string title = "DASH SHI | Email Ref Number | CDC";


        private Team teamModel = new Team();
        private List<TeamEmail>? emails;
        protected int teamID;

        private TeamEmailsDTO? teamEmailsDTO;
        private List<TeamEmailsDTO> teamEmailsDtoList = new List<TeamEmailsDTO>();

        string message = string.Empty;

        public List<SelectListItem> emailListForUI = new List<SelectListItem>();

        private bool showAlert = false;
        private readonly CancellationTokenSource _cts = new();
        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                // fire-and-forget so the first render is not blocked
                //_ = DismissAndRedirectAsync(_cts.Token);
                showAlert = false;
            }
        }

        private async Task DismissAndRedirectAsync(CancellationToken token)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(8), token);
                showAlert = false;
                await InvokeAsync(StateHasChanged);     // hide the alert
                navManager.NavigateTo("/default/SHIHome");     // then redirect
                                                        // Use: Nav.NavigateTo("/default/SHIHome", forceLoad: true) if it's a server route
            }
            catch (TaskCanceledException) { /* ignore */ }
        }
        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
        }
        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/default/EmailRN.aspx
            // need TeamID  usp_Get_Team_By_Team_ID
            // API - api/Teams/23, not ready yet, but functional in API project

        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            teamID = GetTeamId();
            if (httpClient != null)
            {
                try
                {
                    emails = (await httpClient.GetTeamEmails(teamID)).ToList();
                    int emailId = 1;
                    if (emails != null && emails.Any())
                    {
                        foreach (var email in emails)
                        {
                            teamEmailsDTO = new TeamEmailsDTO
                            {
                                IsCheceked = false,
                                TeamMemberEmail = email.TeamMemberEmail,
                                TeamMemberEmailID = emailId,

                            };
                            teamEmailsDtoList.Add(teamEmailsDTO);
                            emailId = +1;
                        };

                        teamModel = await httpClient.TeamsGETAsync(teamID);
                        teamName = teamModel.TeamName;
                        teamState = teamModel.StateCode;
                        teamDistrict = teamModel.DistrictId;
                        teamSchool = teamModel.SchoolId;
                        teamAssesmentType = teamModel.AssessmentType.AssessmentTypeText;
                        teamRefNumber = teamModel.ReferenceNumber;
                    }
                }
                catch (ApiException ex)
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                catch (Exception ex)
                {
                    string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                    if (strEnvironment == "Development" || strEnvironment == "Local")
                    {
                        message = ex.Message;
                        //LogError(ex);
                    }
                    else
                    {
                        message = NiceMessage.UIMessage;
                        //LogError(ex);
                    }
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);

                }
            }

        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }

        public bool IsAnySelected()
        {
            bool bReturn = false;
            foreach (TeamEmailsDTO teamEmailsDTO in teamEmailsDtoList)
            {
                if (teamEmailsDTO.IsCheceked) { bReturn = true; break; }

            }
            return bReturn;
        }
        public async Task HandleEmailsAsync()
        {
            string strEmail = "";
            ///No API, just email
            message = String.Empty;
            if (IsAnySelected())
            {
                List<SelectListItem> emaillList = new List<SelectListItem>();
                foreach (var teamEmail in teamEmailsDtoList)
                {
                    if (teamEmail.IsCheceked == true)
                    {
                        emaillList.Add(new SelectListItem { Text = teamEmail.TeamMemberEmail });

                    }
                }
                //Email
                emailListForUI = emaillList;

                var emailAddresses = emailListForUI.Select(item => item.Text).ToList();
                var emailCsv = string.Join(",", emailAddresses);

                EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                emailHelper.EmailReferenceNumber(teamRefNumber, emaillList);

                //ShowSuccessToastAndRedirect(string.Format("Reference number has been successfully sent. Your team’s SHI reference number has been sent to the following team members: {0}", emailCsv), "/default/SHIHome");
                // Show new message and redirect
                showAlert = true;
                StateHasChanged();

                await DismissAndRedirectAsync(_cts.Token);
            }
            else
            {
                message = "Please select at least one email address";
            }

        }

        public void ShowSuccessToastAndRedirect(string message, string redirectToUrl, int toastDuration = 8000)
        {
            toastService.ShowSuccess(message);

            // Set up a timer to navigate after the toast is presumed to have closed
            var timer = new System.Timers.Timer(toastDuration);
            timer.Elapsed += (sender, args) =>
            {
                timer.Stop(); // Stop the timer
                navManager.NavigateTo(redirectToUrl); // Redirect
            };
            timer.Start(); // Start the timer
        }

        protected int GetTeamId()
        {
            string strTeamId = string.Empty;
            int intReturnTeamId = 0;

            if (httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role) != null)
            {
                if (httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role) != null)
                {
                    strTeamId = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role).Value;
                    {
                        intReturnTeamId = int.Parse(strTeamId);
                    }
                }
            }
            return intReturnTeamId;
        }
    }
}
