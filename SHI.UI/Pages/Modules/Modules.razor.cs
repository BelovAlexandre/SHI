using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;


namespace SHI.UI.Pages.Modules
{
    public partial class Modules
    {
        private string title = "DASH SHI | Modules | CDC";
        string message = string.Empty;
        List<ModuleWithStatus> modules = new List<ModuleWithStatus>();
        List<LkuHealthTopicRead> healthTopicsAll = new List<LkuHealthTopicRead>();
        ModuleViewData moduleViewData;
        List<ModuleViewData> moduleViewDatas = new List<ModuleViewData>();
        protected SessionSHI? sessionSHI = new SessionSHI();
        protected int teamID;
        private string isOldShiValue;
        [Inject] public IJSRuntime JSRuntime { get; set; }



        private async Task ExportToExcel()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | CSV | allmod ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            string apiLocation = Configuration.GetValue<string>("APPLICATION_URL");
            navManager.NavigateTo(apiLocation + "/api/ToExcel/" + indexID.Value, true);


        }
        protected async Task LoadModules()
        {
            try
            {
                modules = (await httpClient.ModuleWithStatusAsync(indexID.Value)).ToList();
                if (modules != null && modules.Any())
                {
                    healthTopicsAll = (await httpClient.GetHealthTopicsRead(1)).ToList();
                    if (healthTopicsAll != null && healthTopicsAll.Any())
                    {
                        //Images
                        foreach (var item in healthTopicsAll)
                        {
                            item.HealthTopicImagePatch = "../images/" + item.HealthTopicId + ".png";
                        }
                    }
                    foreach (ModuleWithStatus module in modules)
                    {
                        //set questionId session value to default until user select a different module
                        if (modules.First() == module)
                        {
                            ///zxo7 - set to FirstQuestionId, if AnsweredQuestionId == 0
                            ///That should work for both scenarios:
                            if (module.AnsweredQuestionId == 0)
                            {
                                await sessionStorage.SetItemAsync("QuestionId", module.FirstQuestionId);
                            }
                            else
                            {
                                await sessionStorage.SetItemAsync("QuestionId", module.AnsweredQuestionId);
                            }

                        }
                        moduleViewData = new ModuleViewData
                        {
                            TeamIndexID = indexID.Value,
                            ModuleId = (byte)module.ModuleId,
                            DispModule = module.DispModule,
                            DiscussionQuestionStatus = module.DiscussionQuestionStatus,
                            ScoreCardQuestionsStatus = module.ScoreCardQuestionsStatus,
                            FirstQuestionId = module.FirstQuestionId,
                            AnsweredQuestionId = module.AnsweredQuestionId,
                            ModuleStatus = module.ModuleStatus

                        };
                        //Images
                        if (module.HealthTopics != null && module.HealthTopics.Length > 0)
                        {
                            List<int> listIDs = module.HealthTopics.Split(',').Select(int.Parse).ToList();
                            List<VMimage> imageList = new List<VMimage>();
                            foreach (int iD in listIDs)
                            {
                                VMimage vMimage = new VMimage
                                {
                                    ImagePatch = "../images/" + iD + ".png",
                                    ImageTitle = GetImageTitle(iD),
                                };
                                imageList.Add(vMimage);
                            }
                            moduleViewData.vMimages = imageList;

                        }
                        moduleViewDatas.Add(moduleViewData);
                    }

                }
                isUpdatingQuestion = false;
            }
            catch (ApiException ex)
            {

                message = NiceMessage.FiveHundredMessage;

                isUpdatingQuestion = false;
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);

            }
            catch (Exception ex)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = ex.Message;
                    //LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    //LogError(ex);
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
                isUpdatingQuestion = false;

            }

        }
        private string GetImageTitle(int imageID)
        {
            string strTitle = string.Empty;
            if (healthTopicsAll != null && healthTopicsAll.Any())
            {
                LkuHealthTopicRead HealthTopic = healthTopicsAll.Where(x => x.HealthTopicId == imageID).FirstOrDefault();
                if (HealthTopic != null)
                {
                    strTitle = HealthTopic.HealthTopic;

                }
            }
            return strTitle;
        }

        protected override async void OnInitialized()
        {
            isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");

            // Origin - https://localhost/ShiPublic/Modules/Modules.aspx
            //await GetEditiondata();
        }



        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            if (indexID.HasValue)
            {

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
                }
                catch (ApiException ex)
                {

                    if (ex.StatusCode == 404)
                    {
                        navManager.NavigateTo("api/noaccesslogout", true);
                        // ignore
                    }
                }

                await CheckReadOnly();
                await LoadModules();
            }
            else
            {
                message = "Please provide valid Index ID";
            }
            await base.OnInitializedAsync();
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

            // we have correct indexID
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
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

        }
        private async Task SaveToPdf()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | PDF | allmod ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            await JSRuntime.InvokeVoidAsync("SaveToPdf");
        }

        private async Task InvokeInteractionMetrics()
        {
            //custom metrics interaction invoke SHI | click-resources | {location, Q#}
            string customMetricString = $" SHI | click-resources | allmod ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
        }
    }
}
