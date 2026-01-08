using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.Default
{

    public partial class SHIHome
    {
        private string title = "DASH SHI | SHI Home | CDC";
        string message = string.Empty;
        protected int teamID;
        protected string? teamName;
        protected SessionSHI? sessionSHI = new SessionSHI();
        //protected string SHI_EDITION = string.Empty;
        protected int editionId;
        protected int ModuleId;
        protected int FirstQuestionId;
        public string linkToLastSave = string.Empty;
        protected int EditionStatusId = 0;

        private Team currentTeam;
        private TeamIndex currentSHI;



        private void ExportToExcel()
        {
            string apiLocation = Configuration.GetValue<string>("APPLICATION_URL");
            navManager.NavigateTo(apiLocation + "/api/ToExcel/" + teamIndexId, true);


        }



        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/default/SHIHome.aspx?NoSHI=0
            // how to - https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle?view=aspnetcore-7.0
        }
        protected override async Task OnInitializedAsync()
        {
            // That is latest edition 2017
            //SHI_EDITION = Configuration.GetValue<string>("SHI_EDITION");



            teamID = GetTeamId();
            hideHeader = true;
            hideEditionData = false;
            hideResumeButton = false;
            // Only show if Years
            try
            {


                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                if (sessionSHI != null)
                {
                    if (sessionSHI.TeamId == 0)
                    {
                        hideEditionData = true;
                        navManager.NavigateTo("/SHIOptions/NewSHI");
                        return;
                    }

                    IndexName = sessionSHI.IndexName;
                    editionId = sessionSHI.EditionId;
                    teamIndexId = sessionSHI.TeamIndexId;

                    LastQuestionNav = sessionSHI.LastQuestionNav;

                    if (sessionSHI.LastEditedDt != null)
                    {
                        lastActivity = sessionSHI.LastEditedDt.Value.ToString("MM/dd/yyyy");
                    }
                    else
                    {
                        lastActivity = sessionSHI.LastLoggedIn.Value.ToString("MM/dd/yyyy");
                    }


                    dateCreated = sessionSHI.CreatedDt.Value.ToString("MM/dd/yyyy");
                    ModuleId = sessionSHI.LastAnsweredModuleId;
                    FirstQuestionId = sessionSHI.LastAnsweredQuestionId;
                    await GetEditiondata();
                    int intOut;
                    int intOut2;
                    ///editionData
                    ///bool yearTest = int.TryParse(strEditionData.Substring(4, 4), out intOut);
                    if (EditionStatusId == 1)
                    {
                        hideHeader = true;
                        hideResumeButton = false;
                        await sessionStorage.SetItemAsync("OldShi", false);
                        await sessionStorage.SetItemAsync("OldShiFromHistory", true);
                    }
                    else //logged in as old shi
                    {
                        hideHeader = false;
                        hideResumeButton = true;
                        await sessionStorage.SetItemAsync("OldShi", true);
                        await sessionStorage.SetItemAsync("OldShiFromHistory", false);
                    }
                    linkToLastSave = "Modules/Questions/" + LastQuestionNav;
                    //linkToLastSave = "Modules/Questions/" + teamIndexId + "/" + ModuleId + "/" + FirstQuestionId;
                    // check for CheckReadOnly
                    //await CheckReadOnly();
                    StateHasChanged();

                    // editionYear 
                    // currentYear = Integer.TryParse(System.Configuration.ConfigurationManager.AppSettings("SHI_EDITION").ToString(), intOut2)

                }
                // Get Edition data

                else
                {
                    message = "Error getting SHI deatils";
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
                    // hide SHI data and redirect to create
                    hideEditionData = true;
                    navManager.NavigateTo("/SHIOptions/NewSHI");
                }
                else if (ex.StatusCode == 500)
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);

                }
                else
                {
                    //LogError(ex);
                    message = NiceMessage.UIMessage;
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

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await MetricsService.InvokeMetricsAsync();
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
                    EditionStatusId = editionData.EditionStatusId;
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
