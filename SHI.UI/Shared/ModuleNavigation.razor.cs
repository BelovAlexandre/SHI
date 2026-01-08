using SHI.UI.Helper;
using SHI.UI.Services.Base;

namespace SHI.UI.Shared
{
    public partial class ModuleNavigation
    {
        SHIHeader SHIHeader { get; set; }
        //protected string SHI_EDITION = string.Empty;
        string message = string.Empty;
        string strModuleHref;
        string strOverallHref;
        string strPlanHref;
        private string moduleClass;

        protected async Task LoadHeaderData()
        {
            // if 404, then not existing indexID. rediret to access denied?
            try
            {
                if (!indexID.HasValue)
                {
                    // User manipulate QS
                    navManager.NavigateTo("api/noaccesslogout", true);
                }
                SHIHeader = await httpClient.SHIHeadersAsync(indexID.Value);
                if (SHIHeader == null)
                {
                    message = "No data laoded for SHI " + indexID.Value.ToString();
                }
                else
                {
                    shiName = SHIHeader.IndexName;
                    shiCreatedOn = SHIHeader.CreatedDt.ToString("MM/dd/yyyy");
                    shiLastActivity = SHIHeader.LastLoggedIn.ToString("MM/dd/yyyy");
                    editionId = SHIHeader.EditionId;

                    strModuleHref = "/modules/modules/" + indexID;
                    strOverallHref = "/Overall/Overall/" + indexID;
                    strPlanHref = "/Plan/Plan/" + indexID;

                    await GetEditiondata();
                }
            }
            catch (ApiException ex)
            {

                if (ex.StatusCode == 404)
                {
                    navManager.NavigateTo("api/noaccesslogout", true);
                    // ignore
                }
            }

        }
        protected async Task<string> GetEditiondata()
        {
            strEditionData = string.Empty;
            // SHI 2017 (7th Edition) 
            try
            {
                VwEdition editionData = await httpClient.VwEditionsGETAsync(editionId);
                if (editionData != null)
                {
                    strEditionData = editionData.Title;

                }
                return strEditionData;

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

                return string.Empty;
            }
        }

        protected override async Task OnInitializedAsync()
        {
            await LoadHeaderData();
        }
        protected override async void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Modules/Modules.aspx
            //await GetEditiondata();
        }

        protected override void OnParametersSet()
        {
            moduleClass = GetNavLinkClass(isQuestionPage);
        }

        private string GetNavLinkClass(bool customCondition)
        {
            return customCondition ? "nav-link active" : "nav-link";
        }
    }
}
