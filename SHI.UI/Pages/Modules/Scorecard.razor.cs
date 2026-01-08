using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;

namespace SHI.UI.Pages.Modules
{
    public partial class Scorecard
    {
        private string title = "DASH SHI | Scorecard | CDC";
        string message = string.Empty;
        [Inject] public IJSRuntime JSRuntime { get; set; }

        ScorecardByModuleScreen? scorecardByModule = null;
        ScorecardByModuleViewModel scorecardByModuleModel = new ScorecardByModuleViewModel();
        IEnumerable<LkuResponseType> lkuResponseTypes = new List<LkuResponseType>();

        IEnumerable<TeamIndexModuleAction>? lstActions;

        WeaknessViewModel? weaknessViewModel;
        StrengthsViewModel? strengthsViewModel;
        TeamIndex teamIndexDeatils = new TeamIndex();
        StrengthWeaknessDelete? StrengthWeaknessDelete { get; set; }
        RecommendationDelete? RecommendationDelete { get; set; }
        protected bool IsNewStrength = false;
        protected bool IsNewWeakness = false;

        protected ActionsLookups? actionsLookups = null;
        protected List<ActionsViewModel> actionsViewModelRO = new List<ActionsViewModel>();
        protected ActionsViewModel? editAction = null;
        protected ActionsViewModel? actionsViewModelAddNew = null;

        List<ModuleWithStatus> modules = new List<ModuleWithStatus>();
        protected SessionSHI? sessionSHI = new SessionSHI();
        protected string isOldShiValue;
        int? currentlyEditingActionNo = null;
        private string originalActionText;


        private async Task ExportToExcel()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | CSV | SCPQMod{ModuleID} ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            string apiLocation = Configuration.GetValue<string>("APPLICATION_URL");
            navManager.NavigateTo(apiLocation + "/api/ToExcel/" + indexID.Value + "/" + ModuleID.Value, true);

        }

        protected async Task<int> GetNextActionNumberAsync()
        {

            if (lstActions == null)
            {
                lstActions = await httpClient.GetActionsAllAsync(TeamId.Value, indexID.Value, ModuleID.Value);
            }
            return lstActions.Count() + 1;



        }

        bool test = false;
        protected async void AddAction()
        {
            isActionAddMode = true;//flag when adding new action 
            HideStrengthWeaknessBtn();

            await LoadAddActionData();
            ActionhHeader = "Add";
            showActionAddButton = false;
            int actionNextNumber = await GetNextActionNumberAsync();
            ActionName = "Action " + actionNextNumber;
            StateHasChanged();


        }
        async Task EditActionAsync(ActionsViewModel actionItem)
        {
            isActionEditMode = true; // shows the edit block
            currentlyEditingActionNo = actionItem.ActionNo; //set action number
            originalActionText = actionItem.ActionText; //get original text
            HideStrengthWeaknessBtn();

            editAction = actionItem;
            // But we need all WeaknessDTO and select only what we have in actionItem
            // we need all now, so lets convert to dto here
            List<ActionWeaknesses> actionWeaknesses = (await httpClient.ActionWeaknessesAsync(EditionId.Value, TeamId.Value, indexID.Value, ModuleID.Value)).ToList();
            actionWeaknesses = actionWeaknesses.DistinctBy(a => a.WeaknessNo).ToList();
            //actionWeaknesses = actionWeaknesses.GroupBy(a=>a.ActionNo).Select(g=>g.FirstOrDefault).ToList();

            ICollection<WeaknessDTO>? weaknessDTOs = new List<WeaknessDTO>();
            if (actionWeaknesses != null && actionWeaknesses.Any())
            {
                foreach (ActionWeaknesses action in actionWeaknesses)
                {
                    WeaknessDTO weaknessDTO = new WeaknessDTO
                    {
                        DisplayNo = action.WeaknessNo,
                        Weakness = action.Weakness,
                        WeaknessNo = action.WeaknessNo,
                        IsSelected = false

                    };
                    weaknessDTOs.Add(weaknessDTO);
                }
            }
            // All weaknessDTOs, if any, need to delect these from editAction.Weaknesses:
            // may  need to check fo any
            if (weaknessDTOs != null && weaknessDTOs.Any())
            {
                foreach (var item in weaknessDTOs)
                {
                    byte wID = (byte)item.WeaknessNo;
                    bool wExists = actionItem.Weaknesses.Any(w => w.WeaknessNo == wID);
                    if (wExists == true)
                    {
                        item.IsSelected = true;
                    }
                }
            }
            editAction.Weaknesses.Clear();
            editAction.Weaknesses = weaknessDTOs;


            ActionhHeader = "Edit";
            ActionName = "Action " + actionItem.ActionNo;
            isActionEditMode = true;
            showActionAddButton = false;
            StateHasChanged();
        }
        /// <summary>
        /// we need to send TeamIndexModuleActionsPOSTAsync TeamIndexModuleAction for new
        /// TeamIndexModuleActionsPUTAsync(int id, TeamIndexModuleAction body) for edit id = actionID
        /// </summary>
        /// <param name="actionItem"></param>
        /// <returns></returns>
        protected async Task SaveAction(ActionsViewModel actionItem)
        {
            isUpdating = true;
            loaderMsg = "Saving...";

            //custom metrics interaction invoke SHI | action-added | {module#}
            string customMetricString = $"SHI | action-added  | {ModuleID}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            try
            {
                ActionAddEditDTO? actionAddEditDTO = null;
                // Get selected Weaknesses
                List<WeaknessDTO> selectedList = null;

                if (actionItem.Weaknesses != null && actionItem.Weaknesses.Any())
                {
                    selectedList = actionItem.Weaknesses.Where(a => a.IsSelected == true).ToList();
                }


                if (!isActionEditMode == true)
                {
                    // saving add new action number = 0
                    actionAddEditDTO = new ActionAddEditDTO
                    {
                        ActionNo = 0,
                        ActionText = actionItem.ActionText,
                        Committment = actionItem.Committment,
                        Cost = actionItem.Cost,
                        Feasibility = actionItem.Feasibility,
                        Importance = actionItem.Importance,
                        Priority = actionItem.Priority,
                        Time = actionItem.Time,
                        EditionId = EditionId.Value,
                        TeamId = TeamId.Value,
                        ModuleId = ModuleID.Value,
                        TeamIndexId = indexID.Value,
                        WeaknessDTOs = selectedList,
                        PageSrc = "M"

                        //Need collection of weekaneses
                    };
                    loaderMsg = "Loading...";
                    var result = await httpClient.TeamIndexModuleActionsPOSTAsync(actionAddEditDTO);
                    isActionAddMode = false;
                    showActionAddButton = true;
                    await LoadActionsData();
                    isActionEditMode = false; // hides the edit block
                    currentlyEditingActionNo = null;
                    StateHasChanged();
                }
                else
                {
                    // save edited
                    actionAddEditDTO = new ActionAddEditDTO
                    {
                        ActionNo = actionItem.ActionNo,
                        ActionText = actionItem.ActionText,
                        Committment = actionItem.Committment,
                        Cost = actionItem.Cost,
                        Feasibility = actionItem.Feasibility,
                        Importance = actionItem.Importance,
                        Priority = actionItem.Priority,
                        Time = actionItem.Time,
                        EditionId = EditionId.Value,
                        TeamId = TeamId.Value,
                        ModuleId = ModuleID.Value,
                        TeamIndexId = indexID.Value,
                        WeaknessDTOs = selectedList,
                        PageSrc = "M"
                        //Need collection of weekaneses
                    };
                    loaderMsg = "Loading...";
                    await httpClient.TeamIndexModuleActionsPUTAsync(actionAddEditDTO.ActionNo, actionAddEditDTO);
                    isActionEditMode = false;
                    await LoadActionsData();
                    showActionAddButton = true;
                    currentlyEditingActionNo = null;
                }
                ShowStrengthWeaknessBtn();

            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error saving Action ";
                    toastService.ShowError(message);
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    //LogError(ex);
                }
                showActionAddButton = true;
                currentlyEditingActionNo = null;
                isActionEditMode = false; // hides the edit block
                isUpdating = false;
                ShowStrengthWeaknessBtn();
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
                showActionAddButton = true;
                currentlyEditingActionNo = null;
                isActionEditMode = false; // hides the edit block
                isUpdating = false;
                ShowStrengthWeaknessBtn();
            }

        }
        void CancelActionEditMode()
        {
            isActionAddMode = false;
            isActionEditMode = false;
            showActionAddButton = true;
            currentlyEditingActionNo = null;


            // Reset the action text to its original value
            if (editAction != null)
            {
                editAction.ActionText = originalActionText;
            }

            if (actionsViewModelRO != null && actionsViewModelRO.Count == 1)
            {
                var emptyItemToRemove = actionsViewModelRO.FirstOrDefault(item =>
                    item.ActionNo == default(byte) &&
                    string.IsNullOrEmpty(item.ActionText) &&
                    item.Committment == default(byte) &&
                    item.Cost == default(byte) &&
                    item.Time == default(byte) &&
                    item.Feasibility == default(byte) &&
                    item.Importance == default(byte)
                );

                if (emptyItemToRemove != null)
                {
                    actionsViewModelRO.Remove(emptyItemToRemove);
                }
            }
            ShowStrengthWeaknessBtn();
            StateHasChanged();
        }
        protected async void DeleteAction(short ActionNo)
        {

            try
            {
                await httpClient.TeamIndexModuleActionsDELETEAsync(EditionId.Value, TeamId.Value, (int)ActionNo, ModuleID.Value, indexID.Value, "M");
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error deleting Action";
                    toastService.ShowError(message);
                }
                else
                {
                    message = ex.Message;
                    toastService.ShowError(String.Format("Error: {0}", message));
                }

            }
            catch (Exception ex)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = ex.Message;
                    //LogError(e);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    //LogError(e);
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
            }

        }
        protected async void DeleteWeakness(short weaknessNumber)
        {
            // Thach, we need link with popup for delete, as we do on SHIHistory
            try
            {
                await httpClient.TeamIndexModuleWeaknessesDELETEAsync(EditionId.Value, TeamId.Value, ModuleID.Value, weaknessNumber, indexID.Value);
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    toastService.ShowError("Failed to delete Weakness");
                }
                else
                {
                    message = ex.Message;
                    toastService.ShowError(String.Format("Error: {0}", message));
                }

            }
            catch (Exception e)
            {
                message = e.Message;
                toastService.ShowError(String.Format("Failed{0}", message));
            }

        }
        protected async void DeleteStrength(int strengthNo)
        {
            try
            {
                await httpClient.TeamIndexModuleStrengthsDELETEAsync(EditionId.Value, TeamId.Value, ModuleID.Value, strengthNo, indexID.Value);
                await LoadStrengthsAndWeaknessesData();
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    toastService.ShowError("Failed to delete Strength");
                }
                else
                {
                    message = ex.Message;
                    toastService.ShowError(String.Format("Error{0}", message));
                }

            }
            catch (Exception e)
            {
                message = e.Message;
                toastService.ShowError(String.Format("Failed{0}", message));
            }



        }
        protected async Task AddWeakness()
        {
            short newWeakNumber = weaknessViewModel.NextWeaknessNo;
            isWeaknessEditMode = true;
            newWeaknessNo = newWeakNumber;
            IsNewWeakness = true;
            HideAddActionBtn();
            // in first columnt display that number
            // in second column textbox, we'll bind later
        }
        void EditWeakness(WeaknessDTO weakItem)
        {
            newWeaknessNo = weakItem.WeaknessNo;
            currentEditingWeaknessNo = newWeaknessNo;
            newWeakness = weakItem.Weakness;
            isWeaknessEditMode = true;
            IsNewWeakness = false;
            HideAddActionBtn();
            isStregnthEditMode = false;
        }

        void CancelWeaknessEditMode()
        {
            // Reset variables and exit edit mode
            newWeakness = "";
            isWeaknessEditMode = false;
            ShowAddActionBtn();
        }
        /// <summary>
        /// Check if WeaknessNo has association with any Action
        /// </summary>
        /// <param name="_EditionId"></param>
        /// <param name="_TeamId"></param>
        /// <param name="_ModuleID"></param>
        /// <param name="_indexID"></param>
        /// <param name="WeaknessNo"></param>
        /// <returns></returns>
        private async Task<bool> CanDelteWeaknessAsync(int _EditionId, int _TeamId, int _ModuleID, int _indexID, int WeaknessNo)
        {
            bool bReturn = true;
            // get list of all Actions
            List<ActionWeaknesses> actionWeaknesses = (await httpClient.ActionWeaknessesAsync(_EditionId, _TeamId, _indexID, _ModuleID)).ToList();
            if (actionWeaknesses != null && actionWeaknesses.Any())
            {
                List<int> lstWWeaknesses = new List<int>();
                foreach (ActionWeaknesses action in actionWeaknesses)
                {
                    if (action.WeaknessNo == WeaknessNo & action.IsChecked == 1)
                    {
                        bReturn = false;
                        break;

                    }
                }


            }
            return bReturn;

        }
        protected async void OpenDeleteModal(string type, int strengthOrWeaknessNo, string description, int _EditionId, int _TeamId, int _ModuleID, int _indexID, string modalId)
        {
            // If Type = "Weakness" check id can be deleted
            if (type == "Weakness")
            {
                bool boolCanDelete = await CanDelteWeaknessAsync(_EditionId, _TeamId, _ModuleID, _indexID, strengthOrWeaknessNo);
                if (boolCanDelete == true)
                {
                    StrengthWeaknessDelete.ShowDeleteModal(type, strengthOrWeaknessNo, description, _EditionId, _TeamId, _ModuleID, _indexID, modalId);
                }
                else
                {
                    toastService.ShowError("Unable to delete item due to association with an Action");
                    await JSRuntime.InvokeVoidAsync("showModal", "weaknessModal");
                    await JSRuntime.InvokeVoidAsync("setFocusOnElementQuery", "#weaknessModal button");

                }
                StateHasChanged();
            }
            else if (type == "Strength")
            {
                //Alex, do we need to check if "Strength" can be deleted? 
                StrengthWeaknessDelete.ShowDeleteModal(type, strengthOrWeaknessNo, description, _EditionId, _TeamId, _ModuleID, _indexID, modalId);
                StateHasChanged();
            }

        }

        protected void OpenrRecommendDeleteModal(int actionNo, string description, int _EditionId, int _TeamId, int _ModuleID, int _indexIDn)
        {
            RecommendationDelete.ShowDeleteModal(actionNo, description, _EditionId, _TeamId, _ModuleID, _indexIDn);

        }

        public async Task HandleCloseDialogBoxEventCB()
        {
            isUpdating = true;
            loaderMsg = "Deleting...";
            await LoadStrengthsAndWeaknessesData();
            isUpdating = false;
            StateHasChanged();
        }

        public async Task HandleCloseRecommendModalEventCB()
        {
            isUpdating = true;
            loaderMsg = "Deleting...";
            await LoadStrengthsAndWeaknessesData();
            await LoadActionsData();
            isUpdating = false;
            StateHasChanged();
        }

        protected async Task AddStrength()
        {
            IsNewStrength = true;
            short newStrNumber = strengthsViewModel.NextStrengthNo;
            isStregnthEditMode = true;
            newStrengthNo = newStrNumber;
            HideAddActionBtn();
            // in first columnt display that number
            // in second column textbox, we'll bind later

        }

        protected void EditStrength(StrengthDTO strength)
        {
            //set strength in edit mode
            showActionAddButton = false;
            IsNewStrength = false;
            isStregnthEditMode = true;
            newStrengthNo = strength.StrengthNo;
            currentEditingStrengthNo = newStrengthNo;
            newStrength = strength.Strength;
            HideAddActionBtn();
            isWeaknessEditMode = false;
        }
        protected async Task SaveWeakness(WeaknessDTO weakness)
        {
            //TODO:  NEED TO SAVE VALUE TO DB 
            //TeamIndexModuleWeakness
            //to add new: WeaknessNo = 0
            // to Edit WeaknessNo = 
            //EditionId , TeamId.Value, indexID.Value ModuleID.Value
            ShowAddActionBtn();

            //custom metrics interaction invoke SHI | weakness-added | {module#}
            string customMetricString = $"SHI | weakness-added  | {ModuleID}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            try
            {
                int intWeaknessNo = 0;
                if (IsNewWeakness == true)
                {
                    intWeaknessNo = 0;
                }
                else
                {
                    intWeaknessNo = weakness.WeaknessNo;
                }
                TeamIndexModuleWeakness objWeakness = new TeamIndexModuleWeakness
                {
                    EditionId = EditionId.Value,
                    TeamId = TeamId.Value,
                    TeamIndexId = indexID.Value,
                    ModuleId = ModuleID.Value,
                    Weakness = weakness.Weakness,
                    WeaknessNo = intWeaknessNo
                };
                if (IsNewWeakness == true)
                {
                    TeamIndexModuleWeakness moduleWeakness = await httpClient.TeamIndexModuleWeaknessesPOSTAsync(objWeakness);
                }
                else
                {
                    await httpClient.TeamIndexModuleWeaknessesPUTAsync(intWeaknessNo, objWeakness);
                }
                await LoadStrengthsAndWeaknessesData();
                await LoadActionsData();


            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error edit Weakness data";
                }
                else
                {
                    message = ex.Message;
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);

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
            weakness.Weakness = newWeakness;
            // Reset variables and exit edit mode
            CancelWeaknessEditMode();
        }
        protected async Task SaveStrength(StrengthDTO strength)
        {
            ShowAddActionBtn();
            //custom metrics interaction invoke SHI | strength-added | {module#}
            string customMetricString = $"SHI | strength-added  | {ModuleID}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            try
            {
                TeamIndexModule teamIndexModule = new TeamIndexModule();
                int intStrengthNo = 0;
                if (IsNewStrength == true)
                {
                    intStrengthNo = 0;
                }
                else
                {
                    intStrengthNo = strength.StrengthNo;
                }
                TeamIndexModuleStrength objStrength = new TeamIndexModuleStrength
                {
                    EditionId = EditionId.Value,
                    TeamId = TeamId.Value,
                    TeamIndexId = indexID.Value,
                    ModuleId = ModuleID.Value,
                    Strength = strength.Strength,
                    StrengthNo = intStrengthNo,

                    //TeamIndexModule = teamIndexModule
                };
                if (IsNewStrength == true)
                {
                    TeamIndexModuleStrength moduleStrength = await httpClient.TeamIndexModuleStrengthsPOSTAsync(objStrength);
                }
                else
                {
                    await httpClient.TeamIndexModuleStrengthsPUTAsync((short)objStrength.EditionId, objStrength);
                }
                await LoadStrengthsAndWeaknessesData();
                //StateHasChanged();

            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error edit Strength data";
                }
                else
                {
                    message = ex.Message;

                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
            }
            //TODO: NEED TO SAVE VALUE TO DB 
            strength.Strength = newStrength;



            // Reset variables and exit edit mode
            CancelStrengthEditMode();
        }


        void CancelStrengthEditMode()
        {
            // Reset variables and exit edit mode
            newStrength = "";
            isStregnthEditMode = false;
            ShowAddActionBtn();
        }

        protected void ShowAddActionBtn()
        {
            showActionAddButton = true;
            showActionAddButton_NoData = true;
        }

        protected void HideAddActionBtn()
        {
            showActionAddButton = false;
            showActionAddButton_NoData = false;
        }

        protected void HideStrengthWeaknessBtn()
        {
            hideEdit_StrengthWeakness_btn = true;
            isWeaknessEditMode = false;
            isStregnthEditMode = false;
        }

        protected void ShowStrengthWeaknessBtn()
        {
            hideEdit_StrengthWeakness_btn = false;
        }
        /// <summary>
        /// brand new actionsViewModelAddNew  ActionsViewModel
        /// ActionNo = new number
        /// Committment, Cost, Time all sets to 5
        /// Weaknesses - need to get all
        /// </summary>
        /// <returns></returns>
        /// 
        protected async Task LoadAddActionData()
        {
            try
            {
                // we need EditionId here, check for null, do not load if has value
                if (EditionId == null)
                {
                    teamIndexDeatils = await httpClient.TeamIndexesGETAsync(indexID.Value);
                    if (teamIndexDeatils != null)
                    {
                        EditionId = teamIndexDeatils.EditionId;

                    }
                }
                if (actionsLookups == null)
                {
                    actionsLookups = await httpClient.ActionsLookupsAsync();
                }
                // we need all now, so lets convert to dto here
                // It is workign everywhere, but not for Add new, since Action does not exists yet.
                // should use usp_GetTeamModuleWeaknesses_List or direct select from TeamIndexModuleWeakness and then convert to  ICollection<WeaknessDTO>



                ICollection<WeaknessDTO>? weaknessDTOs = await httpClient.GetAvilableWeaknesses(EditionId.Value, TeamId.Value, indexID.Value, ModuleID.Value);

                //New ActionsViewModel 
                actionsViewModelAddNew = new ActionsViewModel
                {
                    ActionNo = (byte)await GetNextActionNumberAsync(),
                    ActionText = string.Empty,
                    Priority = true,
                    Committment = 0,
                    Cost = 0,
                    Time = 0,
                    Feasibility = 0,
                    Importance = 0,
                    Weaknesses = weaknessDTOs

                };
                editAction = actionsViewModelAddNew;

                isUpdating = false;

            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error geting New action data";
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                isUpdating = false;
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
                isUpdating = false;

            }
        }
        /// <summary>
        ///EditionId.Value  TeamId.Value indexID.Value ModuleID.Value
        /// </summary>
        /// <returns></returns>
        protected async Task LoadActionsData()
        {
            showActionAddButton = true;
            try
            {
                if (actionsViewModelRO != null && actionsViewModelRO.Any())
                {
                    actionsViewModelRO.Clear();
                }

                // we need EditionId here, check for null, do not laod if has value
                if (EditionId == null)
                {
                    teamIndexDeatils = await httpClient.TeamIndexesGETAsync(indexID.Value);
                    if (teamIndexDeatils != null)
                    {
                        EditionId = teamIndexDeatils.EditionId;

                    }
                }
                // Also need ActionsLookups
                actionsLookups = await httpClient.ActionsLookupsAsync();
                // Now need ActionWeaknesses to build Weaknesses list for each Action....
                List<ActionWeaknesses> actionWeaknesses = (await httpClient.ActionWeaknessesAsync(EditionId.Value, TeamId.Value, indexID.Value, ModuleID.Value)).ToList();

                lstActions = await httpClient.GetActionsAllAsync(TeamId.Value, indexID.Value, ModuleID.Value);
                if (lstActions != null && lstActions.Any())
                {
                    // we have action, so display PDF
                    //HideExportPdf = false;
                    // Build ActionsViewModel, but need to get 
                    // avilable Weaknesses weaknessViewModel.Weaknesses
                    // for each ActionID get the list of the ActionWeaknesses (selected)
                    //List<ActionsViewModel> actionsViewModelRO = new List<ActionsViewModel>();
                    foreach (var action in lstActions)
                    {
                        ActionsViewModel item = new ActionsViewModel
                        {
                            ActionNo = (byte)action.ActionNo,
                            ActionText = action.ActionText,
                            Committment = (byte)action.Committment,
                            Cost = (byte)action.Cost,
                            Time = (byte)action.Time,
                            Feasibility = (byte)action.Feasibility,
                            Importance = (byte)action.Importance,
                            Priority = action.Priority,
                            PriorityText = action.Priority == true ? "Yes" : "No",
                            Total = (byte)(action.Committment + action.Cost + action.Time + action.Feasibility + action.Importance),
                            CommittmentText = actionsLookups.Committments.FirstOrDefault(x => x.CommitmentId == action.Committment).CommitmentText,
                            CostText = actionsLookups.Costs.FirstOrDefault(x => x.CostId == action.Cost).CostText,
                            ImportanceText = actionsLookups.Importancies.FirstOrDefault(x => x.ImportanceId == action.Importance).ImportanceText,
                            TimeText = actionsLookups.Times.FirstOrDefault(x => x.TimeId == action.Time).TimeText,
                            FeasibilityText = actionsLookups.Feasibilities.FirstOrDefault(x => x.FeasibilityId == action.Feasibility).FeasibilityText,
                            Weaknesses = GetActionWeaknesses((byte)action.ActionNo, actionWeaknesses)


                        };

                        actionsViewModelRO.Add(item);



                    }
                    if (lstActions.Count() == 5)
                    {
                        showActionAddButton = false;
                    }
                    else
                    {
                        showActionAddButton = true;
                    }

                }
                else
                {
                    showActionAddButton = false;
                    //HideExportPdf = true;
                }
                isUpdating = false;
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "SHI does not have Actions data";
                }
                else
                {
                    message = ex.Message;
                }
                isUpdating = false;
            }
            catch (Exception e)
            {
                message = e.Message;
                isUpdating = false;
            }

        }
        protected ICollection<WeaknessDTO>? GetActionWeaknesses(byte actionNumber, List<ActionWeaknesses> actionWeaknesses)
        {
            if (!actionWeaknesses.Any())
            {
                return null;
            }
            ICollection<WeaknessDTO>? weaknessDTOs = new List<WeaknessDTO>();
            List<ActionWeaknesses> weaknessesByAction = actionWeaknesses.Where(x => x.ActionNo == actionNumber && x.IsChecked == 1).ToList();

            if (weaknessesByAction != null && weaknessesByAction.Any())
            {
                foreach (ActionWeaknesses action in weaknessesByAction)
                {
                    WeaknessDTO weaknessDTO = new WeaknessDTO
                    {
                        DisplayNo = action.WeaknessNo,
                        Weakness = action.Weakness,
                        WeaknessNo = action.WeaknessNo,
                        IsSelected = false
                    };
                    weaknessDTOs.Add(weaknessDTO);
                }
            }
            return weaknessDTOs;
        }
        /// <summary>
        /// Load Strengths and Weaknesses to display
        /// Fro both Add buttons only displayes if count is <= 10
        /// </summary>
        /// <returns></returns>
        /// 

        protected async Task LoadStrengthsAndWeaknessesData()
        {
            try
            {
                // GetHashCode 
                teamIndexDeatils = await httpClient.TeamIndexesGETAsync(indexID.Value);
                if (teamIndexDeatils != null)
                {
                    EditionId = teamIndexDeatils.EditionId;

                }

                StrengthAndWeakness strengthAndWeakness = await httpClient.StrengthAndWeaknessAsync(TeamId.Value, indexID.Value, ModuleID.Value);
                weaknessViewModel = new WeaknessViewModel
                {
                    Weaknesses = strengthAndWeakness.Weaknesses,
                };
                strengthsViewModel = new StrengthsViewModel
                {
                    Strengths = strengthAndWeakness.Strengths,
                };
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
                    message = ex.Message;
                }

            }
            catch (Exception e)
            {
                message = e.Message;
            }

        }
        /// <summary>
        /// Load top table - Scorecard for Questions and Filter by score dropdown
        /// </summary>
        /// <returns></returns>
        protected async Task LoadScoreCardData()
        {
            try
            {
                // Asso need Module name to diplay coreect value
                modules = (await httpClient.ModuleWithStatusAsync(indexID.Value)).ToList();
                // Existing code
                int? currentIndex = modules.FindIndex(m => m.ModuleId == ModuleID.Value);
                bool isLastModule = (currentIndex == modules.Count - 1) || (currentIndex == null);

                IsNextModuleAvailable = !isLastModule && currentIndex != null;

                if (IsNextModuleAvailable)
                {
                    ModuleWithStatus currentModule = modules.Where(m => m.ModuleId == ModuleID.Value).FirstOrDefault();

                    int? nextModuleID = currentModule.NextModuleId;
                    int NextModuleFirstQuestionId = currentModule.NextModuleFirstQuestionId;

                    //NextModuleHref = $"/modules/scorecard/{indexID}/{nextModuleID}"; // Replace "YourRouteHere" with the actual route
                    NextModuleHref = $"/Modules/Questions/" + indexID.Value + "/" + nextModuleID + "/" + NextModuleFirstQuestionId;

                }

                if (modules != null && modules.Any())
                {
                    ModuleName = modules.FirstOrDefault(m => m.ModuleId == ModuleID.Value).DispModule.ToString();
                }
                lkuResponseTypes = await httpClient.LkuResponseTypesAsync();

                scorecardByModule = await httpClient.ScorecardByModulesAsync(indexID.Value, ModuleID.Value);
                if (scorecardByModule != null)
                {
                    if (scorecardByModule.ScorecardByModules != null && scorecardByModule.ScorecardByModules.Any())
                    {
                        scorecardByModuleModel.scorecardWitLinks = new List<ScorecardWitLink>();
                        foreach (ScorecardByModule item in scorecardByModule.ScorecardByModules)
                        {
                            ScorecardWitLink witLink = new ScorecardWitLink
                            {
                                QuestionID = item.QuestionID,
                                QuestionNo = (short)item.QuestionNo,
                                DispQuestion = item.DispQuestion,
                                QuestionLink = "/Modules/Questions/" + indexID.Value + "/" + ModuleID.Value + "/" + item.QuestionID,
                                Score = item.Score,
                                Points = item.Points

                            };
                            switch (witLink.Score)
                            {
                                case "Fully In Place":
                                    witLink.BckgrColor = "rgb(204, 234, 155) !important;";
                                    break;
                                case "Partially In Place":
                                    witLink.BckgrColor = "rgb(245, 238, 166) !important;";
                                    break;
                                case "Under Development":
                                    witLink.BckgrColor = "rgb(192, 233, 255) !important;";
                                    break;
                                case "Not In Place":
                                    witLink.BckgrColor = "rgb(250, 205, 145) !important;";
                                    break;
                                case "Does Not Apply":
                                    witLink.BckgrColor = "rgb(240, 240, 240) !important;";
                                    break;
                            }
                            scorecardByModuleModel.scorecardWitLinks.Add(witLink);
                        }
                        scorecardByModuleModel.Fraction = scorecardByModule.Fraction;
                        scorecardByModuleModel.percent = scorecardByModule.Percent;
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
                    message = ex.Message;
                }

            }
            catch (Exception e)
            {
                message = e.Message;
            }
        }

        private void NavigateToNextModule()
        {
            if (IsNextModuleAvailable)
            {
                navManager.NavigateTo(NextModuleHref, forceLoad: true);
            }
        }

        //hold original data to filter
        private List<ScorecardWitLink> originalScorecardWitLinks;

        private void HandleResponseTypeChange(ChangeEventArgs e)
        {
            // Get value of filter selection
            var selectedValue = e.Value.ToString();
            ResponseType = selectedValue; //setting to UI

            // Check for original data
            if (originalScorecardWitLinks == null)
            {
                // copy original data
                originalScorecardWitLinks = new List<ScorecardWitLink>(scorecardByModuleModel.scorecardWitLinks);
            }
            else
            {
                //reset back to original data to filter
                scorecardByModuleModel.scorecardWitLinks.Clear();
                scorecardByModuleModel.scorecardWitLinks.AddRange(originalScorecardWitLinks);
            }

            //filter data
            if (selectedValue != "All")//if not filtering by All Response Type data
            {
                scorecardByModuleModel.scorecardWitLinks = scorecardByModuleModel.scorecardWitLinks
                    .Where(s => string.Equals(s.Score, selectedValue, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(s => s.Score)
                    .ToList();
            }
            else //filtering by All Response Type Data, revert back to original
            {
                scorecardByModuleModel.scorecardWitLinks = scorecardByModuleModel.scorecardWitLinks;
            }
        }

        protected override async void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Modules/Scorecard.aspx
            // need TeamID  spGetTeam

            // API -  not ready yet, most likly should be redone as we have in WPAT...

            isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");


        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);

            TeamId = GetTeamId();
            await CheckReadOnly().ConfigureAwait(false);

            await LoadScoreCardData();
            await LoadStrengthsAndWeaknessesData();
            await LoadActionsData();
            await base.OnInitializedAsync();
        }
        protected async Task CheckReadOnly()
        {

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

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (isActionEditMode || isActionAddMode)
            {
                // Set focus on the element when it's rendered
                await JSRuntime.InvokeVoidAsync("setFocusOnElement", "ddlPriority");
            }
        }

        private async Task SaveToPdf()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | PDF | SCPQMod{ModuleID} ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            await JSRuntime.InvokeVoidAsync("SaveToPdf");
        }
        private void ScrollToTop()
        {
            JSRuntime.InvokeVoidAsync("window.scrollTo", 0, 0);
        }

        private async Task JumpToPlanningQuestions()
        {
            await JSRuntime.InvokeVoidAsync("scrollToElement", "divPlanningQuestion");
        }

        private void UpdateStrength(ChangeEventArgs e)
        {
            newStrength = e.Value.ToString();
        }

    }
}
