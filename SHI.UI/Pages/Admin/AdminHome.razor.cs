using Microsoft.AspNetCore.Components.Authorization;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Admin
{
    public partial class AdminHome
    {

        private string title = "DASH SHI Admin| Admin Home | CDC";
        string message = string.Empty;
        private int questionId;

        protected ICollection<AdminEdition>? editions;

        private Task<AuthenticationState>? authenticationStateTask { get; set; }
        private string userName;
        protected override async Task OnInitializedAsync()
        {
            //var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            //var ClaimsPrincipalUser = authState.User;
            //string UserName = httpContextAccessor.HttpContext.User.Identity.Name;

            await LoadData();
        }

        /// <summary>
        /// The link Logic:
        /// If editionStausID = 2 then display:
        /// /Admin/ManageEditionInformation/indexID  "Edition Info"
        /// "/Admin/Questions/indexID     Manage Questions
        /// Will be 2 more, but OK for now
        /// If editionStausID != 2 then only one link:
        /// /Admin/Questions/indexID View Questions
        /// </summary>
        /// <returns></returns>
        protected async Task LoadData()
        {
            try
            {
                /// Check id user is authenticated as an Admin:
                /// 
                if (httpClient != null)
                {
                    editions = await httpClient.AdminEditionsAsync();



                }


                //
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
                    StateHasChanged();
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(e);
            }
        }
    }
}
