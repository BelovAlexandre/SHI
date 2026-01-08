using Microsoft.JSInterop;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.Default
{
    public partial class ResetRN
    {
        private string title = "DASH SHI | Reset Ref Number | CDC";
        string message = string.Empty;
        ResetReferenceNumber? resetModel;


        private async Task HandleUpdate()
        {
            try
            {
                ResetReferenceNumber result = await httpClient.ResetReferenceNumbersAsync(resetModel);
                if (result != null)
                {
                    string newRefNumber = result.RefNum;
                    newRefNum = newRefNumber;
                    /// Email new RefNumber
                    EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                    emailHelper.EmailResetReferenceNumber(result.TeamId);
                    StateHasChanged();
                }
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
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);

                }


            }

        }
        protected override void OnInitialized()
        {
            newRefNum = string.Empty;

            int teamID = GetTeamId();
            resetModel = new ResetReferenceNumber
            {
                TeamId = teamID
            };

        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            await base.OnInitializedAsync();
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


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
