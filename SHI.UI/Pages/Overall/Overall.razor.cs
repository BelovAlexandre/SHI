using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.Overall
{
    public partial class Overall
    {
        private string title = "DASH SHI | Overall Scorecard | CDC";
        string message = string.Empty;
        List<OverallScorecard>? overallScorecards = null;
        List<OverallScorecardViewData> viewModel;
        protected int teamID;
        protected SessionSHI? sessionSHI = new SessionSHI();
        [Inject] public IJSRuntime JSRuntime { get; set; }


        private async Task ExportToExcel()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | CSV | Overall ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            string apiLocation = Configuration.GetValue<string>("APPLICATION_URL");
            navManager.NavigateTo(apiLocation + "/api/ToExcel/" + indexID.Value + "/A" + "/B", true);
            //navManager.NavigateTo(apiLocation + "/api/ToExcel/" + indexID.Value + "/A" + "/B", false);
        }
        protected override void OnParametersSet()
        {
            // Get indexID
        }
        protected async Task LoadData()
        {
            try
            {
                int intIndexID = indexID.Value;

                overallScorecards = (List<OverallScorecard>?)await httpClient.OverallScorecardsAsync(intIndexID).ConfigureAwait(false);
                if (overallScorecards != null && overallScorecards.Any())
                {
                    viewModel = new List<OverallScorecardViewData>();

                    foreach (OverallScorecard ovSC in overallScorecards)
                    {
                        OverallScorecardViewData item = new OverallScorecardViewData
                        {
                            ModuleId = (byte)ovSC.ModuleId,
                            ModuleAbbr = ovSC.ModuleAbbr,
                            Module = ovSC.Module,
                            Score = ovSC.Score,
                            Status = ovSC.Status,

                        };
                        viewModel.Add(item);
                    }
                }
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "SHI does not have data";
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }

            }
            catch (Exception ex)
            {
                message = NiceMessage.UIMessage;
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
                //LogError(ex);
            }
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
        protected async Task CheckReadOnly()
        {
            // we have indexID 3751 for read only
            TeamIndex currenTeamIndex = await httpClient.TeamIndexesGETAsync(indexID.Value);
            if (currenTeamIndex != null)
            {
                int intEditionId = currenTeamIndex.EditionId;
                VwEdition editionData = await httpClient.VwEditionsGETAsync(intEditionId);
                if (editionData != null)
                {
                    IsReadOnly = editionData.EditionStatusId == 1 ? false : true;

                }
            }
        }
        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Overall/Overall.aspx
            // how to - 
            // Data - usp_GetOverallScorecard   
        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            try
            {
                // Check if team is own that Index:
                teamID = GetTeamId();
                ICollection<TeamIndex> teamIndices = await httpClient.GetTeamIndexByTeamID(teamID);
                TeamIndex tI = teamIndices.Where(s => s.TeamIndexId == indexID).FirstOrDefault();
                if (tI == null)
                {
                    // Redirect to access denied
                    navManager.NavigateTo("api/noaccesslogout", true);

                }
                await CheckReadOnly().ConfigureAwait(false);
                await LoadData();
            }
            catch (ApiException ex)
            {

                if (ex.StatusCode == 404)
                {
                    navManager.NavigateTo("api/noaccesslogout", true);
                    // ignore
                }
            }



            await base.OnInitializedAsync();
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }

        protected async Task SaveToPdf()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | PDF | Overall ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            await JSRuntime.InvokeVoidAsync("SaveToPdf");
        }
    }
}
