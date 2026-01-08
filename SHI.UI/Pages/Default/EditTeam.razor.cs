using AutoMapper;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.ComponentModel;
using System.Security.Claims;

namespace SHI.UI.Pages.Default
{
    public partial class EditTeam
    {
        private string title = "DASH SHI | Edit Team | CDC";
        string message = string.Empty;
        [Inject] public IJSRuntime JsRuntime { get; set; }
        [Inject] public IMapper mapper { get; set; }

        TeamViewModel RegistrationModel = new TeamViewModel()
        {
            AssessmentTypeId = 1,
        };
        TeamUpdateDto UpdateModel = new TeamUpdateDto();

        TeamUpdateDto SubmitModel;
        List<TeamEmail> teamEmails = new List<TeamEmail>();
        List<SelectListItem> selecttedEmails = new List<SelectListItem>();
        private List<LkuState> states;
        private List<LkuAssessmentType> assessments;
        private Team currentTeam;
        protected SessionSHI? sessionSHI = new SessionSHI();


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

        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Default/RegisterNew.aspx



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
                    int teamID = GetTeamId();
                    sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                    if (sessionSHI != null)
                    {
                        teamIndexId = sessionSHI.TeamIndexId;
                    }
                    currentTeam = await httpClient.TeamsGETAsync(teamID);
                    //Fill data
                    if (currentTeam != null)
                    {
                        UpdateModel = mapper.Map<TeamUpdateDto>(currentTeam);
                        // Need Team emails:
                        // TeamViewModel

                        RegistrationModel = new TeamViewModel
                        {
                            //TeamID = currentTeam.TeamId,
                            TeamName = currentTeam.TeamName,
                            StateCode = currentTeam.StateCode,
                            SchoolId = currentTeam.SchoolId,
                            DistrictId = currentTeam.DistrictId,
                            AssessmentTypeId = currentTeam.AssessmentTypeId,
                            Emails = RegistrationModel.Emails,
                        };
                    }
                    teamEmails = (List<TeamEmail>)await httpClient.GetTeamEmails(teamID);
                    if (teamEmails.Count > 0)
                    {
                        foreach (TeamEmail email in teamEmails)
                        {
                            selecttedEmails.Add(new SelectListItem
                            {
                                Text = email.TeamMemberEmail,
                                Value = email.TeamMemberEmail

                            });
                        }
                        RegistrationModel.hasEmails = true;
                    }
                }
                RegistrationModel.PropertyChanged -= OnRegistrationModelPropertyChanged;
                RegistrationModel.PropertyChanged += OnRegistrationModelPropertyChanged;
                StateHasChanged();
            }


            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else if (ex.StatusCode == 500)
                {
                    message = NiceMessage.FiveHundredMessage;
                }
                else
                {

                    message = ex.Message;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
            }
            catch (Exception ex)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = ex.Message;
                }
                else
                {
                    message = NiceMessage.UIMessage;
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);

            }

            //await base.OnInitializedAsync();
        }

        private void OnRegistrationModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(RegistrationModel.AssessmentTypeId))
            {
                var updatedModel = sender as TeamViewModel;

                RegistrationModel = new TeamViewModel
                {
                    AssessmentTypeId = updatedModel.AssessmentTypeId,
                    DistrictId = updatedModel.DistrictId,
                    Emails = updatedModel.Emails,
                    SchoolId = updatedModel.SchoolId,
                    StateCode = updatedModel.StateCode,
                    TeamMemberEmail = updatedModel.TeamMemberEmail,
                    TeamName = updatedModel.TeamName,
                };
                if (selecttedEmails.Count > 0)
                {
                    RegistrationModel.hasEmails = true;
                }

                RegistrationModel.PropertyChanged -= OnRegistrationModelPropertyChanged;
                RegistrationModel.PropertyChanged += OnRegistrationModelPropertyChanged;
            }
        }


        void OnSelect(ChangeEventArgs e)
        {
            selectedString = e.Value.ToString();
        }

        protected void AddItem()
        {
            ListboxAddItem(RegistrationModel.TeamMemberEmail, RegistrationModel.TeamMemberEmail);
            RegistrationModel.TeamMemberEmail = string.Empty;
            IsButtonDisabled = true;

        }

        protected void HandleKeyPressEmail(string strEmail)
        {
            RegistrationModel.TeamMemberEmail = strEmail;
        }

        protected void ListboxAddItem(string value, string text)
        {
            var result = selecttedEmails.Any(x => x.Value == value);
            if (result == true)
            {
                JsRuntime.InvokeVoidAsync("alert", "Email Already Selected");
            }
            else
            {
                selecttedEmails.Add(new SelectListItem()
                {
                    Value = value,
                    Text = text
                });
            }
        }
        protected void RemoveItem()
        {
            if (!string.IsNullOrEmpty(selectedString))
            {
                ListboxRemoveItem(selectedString, selectedString);
                selectedString = null; // Clear the selection

                if (selecttedEmails.Count > 0)
                {
                    selectedString = selecttedEmails.First().Text;
                }
            }
            else
            {
                JsRuntime.InvokeVoidAsync("alert", "Please select an Email to be removed");
            }
        }

        protected void ListboxRemoveItem(string value, string text)
        {
            var result = selecttedEmails.Any(x => x.Value == value);
            if (result == true)
            {
                var currentitem = selecttedEmails.Single(x => x.Value == value);
                selecttedEmails.Remove(currentitem);
            }
        }



        private async Task HandleUpdate()
        {
            if (RegistrationModel.DoSubmit == true)
            {
                //// Validate
                if (RegistrationModel.AssessmentTypeId == 0)
                {
                    message = "Select Assessment Type";
                    return;
                }
                if (selecttedEmails.Count == 0)
                {

                    message = "Please select at least one email address";
                    return;

                }
                if ((string.IsNullOrEmpty(RegistrationModel.StateCode) || RegistrationModel.StateCode == "0") && (RegistrationModel.AssessmentTypeId != 3))
                {
                    message = "Please select state";
                    return;
                }
                if (RegistrationModel.TeamName == String.Empty)
                {
                    message = "Enter name";
                    return;
                }
                if (string.IsNullOrEmpty(RegistrationModel.DistrictId) & RegistrationModel.AssessmentTypeId != 3)
                {
                    message = "Enter District ID";
                    return;
                }
                if (string.IsNullOrEmpty(RegistrationModel.SchoolId) & RegistrationModel.AssessmentTypeId == 1)
                {
                    message = "Enter School ID";
                    return;
                }
                // Data ToDo - remeber origian values and revert on AssessmentTypeId changed
                if (RegistrationModel.AssessmentTypeId == 2)
                {
                    RegistrationModel.SchoolId = string.Empty;
                }
                if (RegistrationModel.AssessmentTypeId == 3)
                {
                    RegistrationModel.SchoolId = string.Empty;
                    RegistrationModel.DistrictId = string.Empty;
                    RegistrationModel.StateCode = string.Empty;
                }

                try
                {
                    int id = currentTeam.TeamId;
                    TeamUpdateDto updateDto = new TeamUpdateDto
                    {
                        TeamId = currentTeam.TeamId,
                        TeamName = RegistrationModel.TeamName.Trim(),
                        StateCode = RegistrationModel.StateCode,
                        AssessmentTypeId = RegistrationModel.AssessmentTypeId,
                        DistrictId = RegistrationModel.DistrictId,
                        SchoolId = RegistrationModel.SchoolId,
                        Emails = selecttedEmails,
                        ReferenceNumber = currentTeam.ReferenceNumber

                    };

                    await httpClient.TeamsPUTAsync(id, updateDto);

                    // Send Update Email  
                    EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                    emailHelper.SendEditTeamInfoEmail(id);
                    showConformation = true;
                    /// Tach to impliment Message (PopUp)
                }
                catch (ApiException ex)
                {
                    if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                    {
                        // ignore
                    }
                    else if (ex.StatusCode == 500)
                    {
                        message = NiceMessage.FiveHundredMessage;
                        ErrorLogger errorLogger = new ErrorLogger(Configuration);
                        errorLogger.LogError(ex);
                    }
                    else
                    {

                        message = ex.Message;
                        ErrorLogger errorLogger = new ErrorLogger(Configuration);
                        errorLogger.LogError(ex);
                    }


                }
            }
        }

        public async Task HandlEmails()
        {
            try
            {
                //Body: NewTeam
                EmailDetail emailBody = await httpClient.EmailDetailsAsync(1);
                string TeamName = SubmitModel.TeamName;
                //newRefNumber already populated
                // Emails:  SubmitModel.Emails


            }
            catch (Exception e)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = e.Message;
                }
                else
                {
                    message = NiceMessage.UIMessage;
                }

            }
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }
    }
}
