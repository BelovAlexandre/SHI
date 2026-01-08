using Microsoft.AspNetCore.Components;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Default
{
    public partial class ForgetRN
    {
        private string title = "DASH SHI | Forget Ref Number | CDC";
        string message = string.Empty;
        List<TeamLight> teamsList = new List<TeamLight>();
        ForgotRefNumberViewModel ForgotRefNumberModel = new ForgotRefNumberViewModel();
        protected ContactSupport? ContactSupport { get; set; }

        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/default/Forget.aspx
            List<TeamLight> teamsList = new List<TeamLight>();

        }

        protected void OpenContactUs()
        {
            ContactSupport.ShowContactUsAsync();
        }
        private async Task HandleSubmit()
        {
            try
            {
                message = string.Empty;
                if (ForgotRefNumberModel.DoSubmit == false)
                {
                    if (!String.IsNullOrEmpty(ForgotRefNumberModel.TeamMemberEmail))
                    {
                        if (httpClient != null)
                        {
                            teamsList = (await httpClient.GetTeamsByEmail(ForgotRefNumberModel.TeamMemberEmail)).ToList();
                            if (teamsList.Count > 0)
                            {
                                ForgotRefNumberModel.NotFound = false;
                            }
                        }
                    }
                    else
                    {
                        message = "Please enter email address";
                    }
                }
                else
                {
                    if (ForgotRefNumberModel.TeamId <= 0)
                    {
                        message = "Please select your Team";
                        return;
                    }
                    // Submit (5) 
                    // No API, Just email to ForgotRefNumberModel.TeamMemberEmail and ForgotRefNumberModel.TeamId to get RefNumber
                    EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                    emailHelper.EmailForgotRefNumber(ForgotRefNumberModel.TeamId, ForgotRefNumberModel.TeamMemberEmail);

                    ForgotRefNumberModel.HasSent = true;
                    message = string.Empty;
                }
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {

                }
                else if (ex.StatusCode == 404)
                {
                    ForgotRefNumberModel.NotFound = true;
                    message = "The submitted email address is not associated with a SHI account. Enter a different email address below to try again.";
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }

            }
        }
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }

        private void OnEmailInputChange(ChangeEventArgs e)
        {
            message = ""; //reset error message
        }
    }
}
