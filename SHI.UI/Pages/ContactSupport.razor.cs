using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages
{
    public partial class ContactSupport
    {
        private List<LkuOrganization> orgTypes;
        private List<LkuSubject> subjects;

        ContactUsModel contactUs = new ContactUsModel();

        string message = string.Empty;
        bool isSentEmail = false;
        public bool ShowModal { get; set; }
        private ElementReference modalRef;
        string modalId = "contactModal";
        private DotNetObjectReference<ContactSupport> dotNetHelper;

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
            StateHasChanged();
        }

        protected async Task LoadData()
        {
            try
            {
                contactUs = new ContactUsModel();
                orgTypes = (await httpClient.LkuOrganizationsAsync()).ToList();
                subjects = (await httpClient.LkuSubjectsAsync()).ToList();
                if (orgTypes != null)
                {
                    contactUs.Organizations = orgTypes;
                }
                if (subjects != null)
                {
                    contactUs.Subjects = subjects;
                }
            }
            catch (ApiException ex)
            {
                message = NiceMessage.FiveHundredMessage;
            }
            catch (Exception e)
            {
                message = NiceMessage.UIMessage;
            }
        }

        private async Task HandleContactSupport()
        {
            if (isSentEmail == false)
            {
                // Send Contact Us Email  
                EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                emailHelper.SendContactUsEmail(contactUs);
                isSentEmail = true;

                // Clear the form data
                _formattedPhone = string.Empty;
                contactUs = new ContactUsModel();
                await CloseContactUs();
                toastService.ShowSuccess("Thank you. Your message has been sent.");
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();
        }

        public async Task ShowContactUsAsync()
        {
            // reset values if any
            await LoadData();
            isSentEmail = false;
            ShowModal = true;
            StateHasChanged();
            dotNetHelper = DotNetObjectReference.Create(this);
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.setFocusTrap", dotNetHelper, "CloseContactUs");
        }

        [JSInvokable]
        public async Task CloseContactUs()
        {
            isSentEmail = true;
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.removeFocusTrap", modalId);
            ShowModal = false;
            // Clear the form data
            _formattedPhone = string.Empty;
            contactUs = new ContactUsModel();
            StateHasChanged();
        }

    }
}
