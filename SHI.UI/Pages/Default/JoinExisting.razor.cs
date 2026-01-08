using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Default
{
    public partial class JoinExisting
    {
        private string title = "DASH SHI | Join Existing | CDC";
        string message = string.Empty;
        //protected IEnumerable<TeamLight>? SerachResult = null;
        protected List<TeamLight>? SerachResult = null;
        protected JoinExistingSendEmailViewModel? emailViewModel = null;

        protected JoinExistingViewModel SerarchModel = new JoinExistingViewModel()
        {
            AssessmentTypeId = 1
        };


        private List<LkuState>? states;
        private List<LkuAssessmentType>? assessments;

        private void CanacelEmail()
        {
            ///reset search -  clean fields
            SerarchModel = new JoinExistingViewModel()
            {
                AssessmentTypeId = 1
            };
            hasResults = false;
            showSearchTeam = true;
            showConformation = false;
            message = string.Empty;
            StateHasChanged();

        }
        private async Task HandleSendEmail()
        {
            /// Validate:
            message = string.Empty;
            if (emailViewModel.SelectedTeamId == 0)
            {
                message = "Select the Team";
                return;
            }
            if (string.IsNullOrEmpty(emailViewModel.EmailAddress))
            {
                message = "Please enter your email address";
                return;
            }
            else
            {
                if (Helper.Validator.IsValidEmailFormat(emailViewModel.EmailAddress) == false)
                {
                    message = "Please use correct email address format";
                    return;
                }
            }
            // once we here

            try
            {
                // Send Update Email  
                string strTeamName = SerachResult.Where(s => s.TeamId == emailViewModel.SelectedTeamId).FirstOrDefault().TeamName;

                string JoinMessage = emailViewModel.Message = String.IsNullOrEmpty(emailViewModel.Message.Trim()) ? string.Empty : emailViewModel.Message.Trim();

                EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                emailHelper.SendJoinTeamEmail(emailViewModel.SelectedTeamId, strTeamName, emailViewModel.EmailAddress, JoinMessage);
                showConformation = true;
                // disable button
                /// Tach to impliment Message (no PopUp)
            }
            catch (Exception ex)
            {
                showConformation = false;
                message = ex.Message;
            }
        }
        private async Task HandleSearch()
        {
            //Validation
            message = string.Empty;
            if (SerarchModel.AssessmentTypeId == 0)
            {
                message = "Select Assessment Type";
                return;
            }
            if (SerarchModel.AssessmentTypeId == 2)
            {
                //State and District
                if ((string.IsNullOrEmpty(SerarchModel.StateCode) || SerarchModel.StateCode == "0"))
                {
                    message = "Select State";
                    return;
                }
                if (string.IsNullOrEmpty(SerarchModel.DistrictId))
                {
                    message = "Enter District ID";
                    return;
                }

            }
            if (SerarchModel.AssessmentTypeId == 1)
            {
                // State SchoolId and District
                if ((string.IsNullOrEmpty(SerarchModel.StateCode) || SerarchModel.StateCode == "0"))
                {
                    message = "Select State";
                    return;
                }
                if (string.IsNullOrEmpty(SerarchModel.DistrictId))
                {
                    message = "Enter District ID";
                    return;
                }
                if (string.IsNullOrEmpty(SerarchModel.SchoolId))
                {
                    message = "Enter School ID";
                    return;
                }
            }


            try
            {
                // to avoid routign issue with an empty string try to use "[Null]"
                string strDistrictId = string.Empty;
                string strSchoolId = string.Empty;

                if (string.IsNullOrEmpty(SerarchModel.DistrictId.Trim()))
                {
                    strDistrictId = "[Null]";
                }
                else
                {
                    strDistrictId = SerarchModel.DistrictId.Trim();
                }
                if (string.IsNullOrEmpty(SerarchModel.SchoolId.Trim()))
                {
                    strSchoolId = "[Null]";
                }
                else
                {
                    strSchoolId = SerarchModel.SchoolId.Trim();
                }
                // to avoid 
                SerachResult = (List<TeamLight>?)await httpClient.TeamLightsGetSearchAsync(SerarchModel.AssessmentTypeId, SerarchModel.StateCode, strDistrictId, strSchoolId).ConfigureAwait(false);

                if (SerachResult != null && SerachResult.Any())
                {
                    hasResults = true;
                    showSearchTeam = false;

                    // If we here, we gotTeam or Teams, Lets build theobject for email
                    string AssesemtTypeName = assessments.FirstOrDefault(a => a.AssessmentTypeId == SerarchModel.AssessmentTypeId).AssessmentTypeText;
                    /// Thach that is a model to bind to send email part
                    /// SHould be button on click - HandleSendEmail()
                    /// also we have 2 booleans - showSearchTeam showSendEmailTeam
                    /// You can use it for hide show
                    /// to bind use Message and Message and EmailAddress  for these 2 empty boxes
                    emailViewModel = new JoinExistingSendEmailViewModel
                    {
                        Assessment = AssesemtTypeName,
                        StateCode = SerarchModel.StateCode == "0" ? string.Empty : SerarchModel.StateCode,
                        SchoolId = SerarchModel.SchoolId == "[Null]" ? string.Empty : SerarchModel.SchoolId,
                        DistrictId = SerarchModel.DistrictId == "[Null]" ? string.Empty : SerarchModel.DistrictId,
                        TeamsList = SerachResult,
                    };

                }
                else
                {
                    // Thach, you can do better here, but basicly we should never be here
                    hasResults = false;
                    message = "Team not found, please try again";


                }
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else if (ex.StatusCode == 404)
                {
                    message = "Team not found, please try again";
                    // reset model to clean the fields
                    SerarchModel.DistrictId = string.Empty;
                    SerarchModel.SchoolId = string.Empty;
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
                message = ex.Message;
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
            }
        }
        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/default/JoinExisting.aspx
            // need usp_GetTeamSearchScreenValues
            // API - , not ready yet, 

        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            try
            {
                if (httpClient != null)
                {
                    states = (await httpClient.StatesAsync()).ToList();
                    assessments = (await httpClient.AssessmentTypesAsync()).ToList();
                }
                StateHasChanged();
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else if (ex.StatusCode == 404)
                {
                    message = "Team not found, please try again";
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
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }
    }
}
