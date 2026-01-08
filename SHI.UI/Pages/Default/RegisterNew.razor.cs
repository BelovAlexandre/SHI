using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.ComponentModel;

namespace SHI.UI.Pages.Default
{
    public partial class RegisterNew
    {
        private string title = "DASH SHI | Register | CDC";
        string message = string.Empty;
        private EditContext editContext;

        [Inject] public IJSRuntime JsRuntime { get; set; }

        TeamViewModel RegistrationModel = new TeamViewModel()
        {
            AssessmentTypeId = 1,
        };

        //private EditContext? editContext { get; set; }
        //private ValidationMessageStore messageStore;


        TeamCreateDto SubmitModel = new TeamCreateDto();
        List<SelectListItem> selecttedEmails = new List<SelectListItem>();
        private List<LkuState>? states;
        private List<LkuAssessmentType>? assessments;
        private string newRefNumber = string.Empty;
        private int newTeamID = 0;

        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Default/RegisterNew.aspx
            //editContext = new EditContext(SubmitModel);
            //messageStore = new ValidationMessageStore(editContext);
        }
        protected override async Task OnInitializedAsync()
        {
            // Detach any previous event handlers.
            if (RegistrationModel != null)
            {
                RegistrationModel.PropertyChanged -= OnRegistrationModelPropertyChanged;
            }

            // If RegistrationModel hasn't been initialized yet, initialize it here.
            if (RegistrationModel == null)
            {
                RegistrationModel = new TeamViewModel(); // Replace with the actual type.
            }

            // Attach the property changed event handler to the new RegistrationModel.
            RegistrationModel.PropertyChanged += OnRegistrationModelPropertyChanged;

            // Initialize the EditContext.
            editContext = new EditContext(RegistrationModel);

            try
            {
                await JSRuntime.InvokeVoidAsync("initMetrics", title);

                // Fetch data for states and assessments.
                if (httpClient != null)
                {
                    states = (await httpClient.StatesAsync()).ToList();
                    assessments = (await httpClient.AssessmentTypesAsync()).ToList();
                }

                // Update the UI after all data fetching is complete.
                StateHasChanged();
            }
            catch (ApiException ex)
            {
                // Handle exceptions based on HTTP status code.
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // Ignore
                }
                else if (ex.StatusCode == 404)
                {
                    message = "Team not found, please try again.";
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

                await SetFocusToValidateMessage();
            }
            // Optionally call the base method if needed.
            // await base.OnInitializedAsync();
        }


        private void OnRegistrationModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(RegistrationModel.AssessmentTypeId))
            {
                StateHasChanged();
                var updatedModel = sender as TeamViewModel;

                RegistrationModel = new TeamViewModel
                {
                    AssessmentTypeId = RegistrationModel.AssessmentTypeId,
                    DistrictId = RegistrationModel.DistrictId,
                    Emails = RegistrationModel.Emails,
                    SchoolId = RegistrationModel.SchoolId,
                    StateCode = RegistrationModel.StateCode,
                    TeamMemberEmail = RegistrationModel.TeamMemberEmail,
                    TeamName = RegistrationModel.TeamName
                };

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
                JsRuntime.InvokeVoidAsync("alert", "Please select Email To be removed");
            }
            if (selecttedEmails.Count == 0)
            {
                RegistrationModel.hasEmails = false;
                message = "Please select at least one email address";
                StateHasChanged();

            }//use to bypass data annotation on email field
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
            if (selecttedEmails.Count > 0)
            {
                RegistrationModel.hasEmails = true;
                var isValid = editContext.Validate();
                editContext = new EditContext(RegistrationModel);
                StateHasChanged();
            }//use to bypass data annotation on email field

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

        private async Task<bool> DoesTeamExists(string TeamName)
        {


            return await httpClient.DoesTeamExists(TeamName);

        }

        private async Task HandleRegistration()
        {
            message = string.Empty;
            isSubmitting = false;

            bool DoesExist = await DoesTeamExists(RegistrationModel.TeamName);
            if (DoesExist)
            {
                message = String.Format("Team with name <strong>{0}</strong> already exists, please use different name", RegistrationModel.TeamName);
                await SetFocusToValidateMessage();
                return;
            }
            if (RegistrationModel.DoSubmit == true)
            {
                //editContext.Validate();
                // Validate 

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
                // Prepare data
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

                    // Submit
                    SubmitModel.TeamName = RegistrationModel.TeamName.Trim();
                    SubmitModel.StateCode = RegistrationModel.StateCode;
                    SubmitModel.AssessmentTypeId = RegistrationModel.AssessmentTypeId;
                    SubmitModel.DistrictId = RegistrationModel.DistrictId;
                    SubmitModel.SchoolId = RegistrationModel.SchoolId;
                    SubmitModel.Emails = selecttedEmails;
                    Team result = await httpClient.TeamsPOSTAsync(SubmitModel);

                    newRefNumber = result.ReferenceNumber;
                    newTeamID = result.TeamId;
                    // Send Create Email  
                    EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                    emailHelper.SendCreatedNewTeamEmail(newTeamID, newRefNumber);

                    /// Tach to impliment Message (PopUp)
                    isSubmitting = false;
                    showConformation = true;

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
                    else if (ex.StatusCode == 499)
                    {
                        message = "Team name already exists, please use different name";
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
                    await SetFocusToValidateMessage();

                    isSubmitting = false;
                }

            }
            if (RegistrationModel.AddEmail == true)
            {
                // Add email
                ListboxAddItem(RegistrationModel.TeamMemberEmail, RegistrationModel.TeamMemberEmail);
            }
            if (RegistrationModel.RemoveEmail == true)
            {
                // Remove email
                ListboxRemoveItem(RegistrationModel.TeamMemberEmail, RegistrationModel.TeamMemberEmail);
            }

            isSubmitting = false;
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
            catch (Exception)
            {

                throw;
            }
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
        }

        // Ensure focus is set when the component is rendered.
        private async Task SetFocusToValidateMessage()
        {
            if (!string.IsNullOrEmpty(message))
            {
                await JSRuntime.InvokeVoidAsync("setFocusOnElement", "alertMessage");
            }
        }

        private void UpdateTeamNameButtonState(ChangeEventArgs e)
        {
            // Clear any previous error messages
            message = "";
            string inputValue = e.Value.ToString();

            StateHasChanged();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await SetFocusToValidateMessage();
        }


        //submit
        private void OnSubmitClick()
        {
            isSubmitting = true;
            RegistrationModel.DoSubmit = true;
        }
    }
}
