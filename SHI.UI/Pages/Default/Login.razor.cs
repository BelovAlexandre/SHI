using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Default
{
    public partial class Login
    {

        LoginModel loginModel = new LoginModel();
        protected string GlobalAlertMessage;

        private string title = "DASH SHI | SHI Login | CDC";
        string message = string.Empty;
        private bool isLoading = false;

        string refNumber = string.Empty;
        public string LandingPage = string.Empty;
        public string FAQPage = string.Empty;
        public string OnlineHelpPage = string.Empty;
        Team team;

        protected override void OnInitialized()
        {
            string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            GlobalAlertMessage = Configuration.GetValue<string>("GlobalAlertMessage");
            OnlineHelpPage = Configuration.GetValue<string>("OnlineHelpPage");
            FAQPage = Configuration.GetValue<string>("FaqPage");
            if (strEnvironment == "Development" || strEnvironment == "Local")
            {
                loginModel.ReferenceNumber = "Kari653708";
            }
        }
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await MetricsService.InvokeMetricsAsync();
            }

        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
        }
        public async Task HandleLogin()
        {
            isLoading = true;
            try
            {
                if (!string.IsNullOrEmpty(loginModel.ReferenceNumber))
                {

                    refNumber = loginModel.ReferenceNumber;
                    team = await httpClient.RefNoAsync(loginModel.ReferenceNumber);
                    if (team is not null)
                    {
                        // Fix for the "/" in old shi
                        if (refNumber.Contains("/"))
                        {

                            refNumber = System.Uri.EscapeDataString(refNumber);
                        }
                        int teamId = team.TeamId;
                        string strTeamName = team.TeamName;
                        if (team.TeamName.Contains("/"))
                        {
                            strTeamName = System.Uri.EscapeDataString(team.TeamName);
                        }
                        else
                        {
                            strTeamName = team.TeamName;

                        }

                        string refNumberID = refNumber + "," + team.TeamId.ToString() + "," + strTeamName;
                        // Navigate to Controller to get identity
                        navManager.NavigateTo($"api/Authen/" + refNumberID, true);
                    }
                    isLoading = false;
                }
                else
                {
                    isLoading = false;
                    message = "Team Reference Number not found, please try again";
                }

            }
            catch (ApiException ex)
            {
                isLoading = false;
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else if (ex.StatusCode == 404)
                {
                    message = "Team not found, please try again";
                    return;
                }
                else if (ex.StatusCode == 500)
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }


            }
            catch (Exception ex)
            {
                isLoading = false;
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = ex.Message;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
            }


        }

    }
}

