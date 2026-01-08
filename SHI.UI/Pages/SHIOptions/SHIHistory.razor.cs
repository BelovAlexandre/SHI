using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.SHIOptions
{
    public partial class SHIHistory
    {
        private string title = "DASH SHI | Manage Assessments | CDC";
        string message = string.Empty;
        protected int teamId;
        protected SHIDelete? SHIDelete { get; set; }
        protected SHIDuplicate? SHIDuplicate { get; set; }
        protected string isOldShiValue;
        protected string isOldShiValueHistory;
        protected SessionSHI? sessionSHI = new SessionSHI();


        List<LkuHealthTopicRead> healthTopicsAll = new List<LkuHealthTopicRead>();


        List<SHIHistoryItem> HistoryItems = new List<SHIHistoryItem>();
        List<SHIHistoryViewModel> HistoryVM = new List<SHIHistoryViewModel>();


        protected override async void OnInitialized()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");
            isOldShiValueHistory = await sessionStorage.GetItemAsStringAsync("OldShiFromHistory");

            if (isOldShiValueHistory == "true") //if combination of old/new shi
            {
                isOldShiValue = "false";
                await sessionStorage.SetItemAsync("OldShi", false); //set here to reset read-only view to normal
            }
        }

        // Method to open the duplicate modal
        protected void OpenDuplicateModal(int teamIndexId, string indexName)
        {
            if (SHIDuplicate != null) // Ensure SHIDuplicate is not null before calling the method
            {
                SHIDuplicate.ShowDuplicateModal(teamIndexId, indexName);
            }
            else
            {
                // Optionally, handle the case where SHIDuplicate is null
                message = "Duplicate modal component is not initialized.";
            }
        }

        protected async Task DoClone(int TeamIndexID, string NewName = "")
        {
            try
            {
                await httpClient.CloneTeamIndexAsync(TeamIndexID, NewName);

                HistoryItems.Clear();
                HistoryVM.Clear();
                await GetData();
                StateHasChanged();
            }
            catch (ApiException apiEx)
            {
                if (apiEx.StatusCode >= 200 && apiEx.StatusCode <= 299)
                {
                    // ignore
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(apiEx);
                }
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
            }
        }
        protected override async Task OnInitializedAsync()
        {
            await GetData();
        }

        protected async Task GetData()
        {
            // Get all data
            teamId = GetTeamId();

            // Data To display:
            try
            {
                ///All Topics
                healthTopicsAll = (await httpClient.GetHealthTopicsRead(1)).ToList();

                if (healthTopicsAll != null && healthTopicsAll.Any())
                {
                    //Images
                    foreach (var item in healthTopicsAll)
                    {
                        item.HealthTopicImagePatch = "../images/" + item.HealthTopicId + ".png";
                    }
                    //one more
                    //LkuHealthTopicRead extraHT = new LkuHealthTopicRead
                    //{
                    //    HealthTopicImagePatch = "../images/" + 99 + ".png",
                    //    HealthTopic = "Module Completed"

                    //};
                    //healthTopicsAll.Add(extraHT);
                }

                HistoryItems = (await httpClient.GetSHIHistoryByTeamID(teamId)).ToList();
                /// Add condition for null
                /// Your team does not have any SHI Assessments' 
                /// and Button to Button: Start a new SHI
                /// 
                if (HistoryItems != null && HistoryItems.Any())
                {
                    //HistoryVM = mapper.Map<List<SHIHistoryViewModel>>(HistoryItems);
                    foreach (SHIHistoryItem hi in HistoryItems)
                    {
                        string strCompletedDate;
                        bool bCompleted = false;

                        if (hi.CompleteDt == null)
                        {
                            strCompletedDate = "N/A";
                        }
                        if (hi.CompleteDt == DateTime.MinValue)
                        {
                            strCompletedDate = "N/A";
                        }
                        else
                        {
                            strCompletedDate = hi.CompleteDt.ToString("MM/dd/yyyy");
                            bCompleted = true;
                        }
                        if (strCompletedDate == "01/01/0001")
                        {
                            strCompletedDate = "N/A";
                            bCompleted = false;
                        }
                        HistoryVM.Add(new SHIHistoryViewModel
                        {
                            TeamIndexId = hi.TeamIndexId,
                            CreatedDt = hi.CreatedDt.DateTime,
                            IndexName = hi.IndexName,
                            SchoolGrade = hi.SchoolGrade,
                            Title = hi.Title,
                            HealthTopics = hi.HealthTopics,
                            CompleteDate = strCompletedDate,
                            Archive = hi.Archive,
                            LastAnsweredModuleId = hi.LastAnsweredModuleId,
                            LastAnsweredQuestionId = hi.LastAnsweredQuestionId,
                            Completed = bCompleted,
                            IsCurrentEdition = hi.IsCurrentEdition

                        });
                    }
                }
                if (HistoryVM != null && HistoryVM.Any())
                {
                    foreach (SHIHistoryViewModel hiVM in HistoryVM)
                    {
                        if (hiVM.IsCurrentEdition == false)
                        {
                            // View scorecard only Overall score card View Scorecard text Overall/Overall/46264
                            // add optional parameter
                            hiVM.ViewLink = "Overall/Overall/" + hiVM.TeamIndexId;
                            hiVM.EditLink = string.Empty;
                            hiVM.ContinueLink = string.Empty;
                            hiVM.ShowCloneButton = false;
                        }
                        else
                        {
                            /// Clone link, we need it in both cases
                            hiVM.ShowCloneButton = true;
                            if (hiVM.Completed == false)
                            {
                                //Continue link  and Delete
                                hiVM.ContinueLink = string.Format("Modules/Questions/{0}/{1}/{2}", hiVM.TeamIndexId.ToString(), hiVM.LastAnsweredModuleId.ToString(), hiVM.LastAnsweredQuestionId.ToString());
                                hiVM.EditLink = string.Empty;
                                hiVM.ViewLink = string.Empty;
                            }
                            else
                            {
                                // View score card Edit and Delete
                                hiVM.ContinueLink = string.Empty;
                                hiVM.EditLink = "/Modules/Modules/" + hiVM.TeamIndexId;
                                hiVM.ViewLink = "/Overall/Overall/" + hiVM.TeamIndexId;
                            }
                        }


                        if (hiVM.HealthTopics.Length > 0)
                        {
                            // Add images
                            List<int> listIDs = hiVM.HealthTopics.Split(',').Select(int.Parse).ToList();
                            foreach (int iD in listIDs)
                            {
                                VMimage vMimage = new VMimage
                                {
                                    ImagePatch = "../images/" + iD + ".png",
                                    ImageTitle = GetImageTitle(iD),
                                };
                                hiVM.vMimages.Add(vMimage);
                            }

                        }




                        //Bind
                    }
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
                    message = "Your team does not have any SHIs.";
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

        protected void OpenDeleteModal(int _indexID, string _indexName)
        {
            SHIDelete.ShowDeleteModal(_indexID, _indexName);
        }

        public async Task HandleCloseDialogBoxEventCB()
        {
            HistoryItems.Clear();
            HistoryVM.Clear();
            await GetData();
            StateHasChanged();
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }
        /// <summary>
        /// ToDo Move to shared componets
        /// </summary>
        /// <returns></returns>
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

        protected async Task CheckReadOnly(int teamIndexId)
        {
            TeamIndex currenTeamIndex = await httpClient.TeamIndexesGETAsync(teamIndexId);
            if (currenTeamIndex != null)
            {
                int intEditionId = currenTeamIndex.EditionId;
                VwEdition editionData = await httpClient.VwEditionsGETAsync(intEditionId);
                int EditionStatusId = editionData.EditionStatusId;

                if (editionData != null)
                {
                    if (EditionStatusId == 1)
                    {
                        await sessionStorage.SetItemAsync("OldShi", false);

                    }
                    else
                    {
                        await sessionStorage.SetItemAsync("OldShi", true);
                    }

                }
            }

        }
    }
}