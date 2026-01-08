using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;



namespace SHI.UI.Pages.Plan
{
    public partial class Plan
    {
        private string title = "DASH SHI | Plan | CDC";
        string message = string.Empty;
        protected SessionSHI? sessionSHI = new SessionSHI();
        protected int teamID;
        protected IEnumerable<TeamIndexModuleActionStepDTO>? teamIndexModuleActionSteps = null;
        List<PlanAction> planActionsVM = new List<PlanAction>();
        protected PlanAction? editAction = null;
        protected IEnumerable<MissedTopPriorityAction>? missedTopPriorityActions = null;
        protected MissedTopPriorityAction? selectedTopPriorityAction = null;
        PlanActionStep planActionStep = new PlanActionStep();
        protected PlanStepsDelete? PlanStepDelete { get; set; }
        protected PlanActionDelete? PlanActionDelete { get; set; }
        protected string isOldShiValue;




        protected override async void OnInitialized()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");
            // Origin - https://localhost/ShiPublic/Plan/Plan.aspx
            // how to - data = 
        }
        protected void CancelAddTopPriority()
        {
            showAddTopPriority = false;
            StateHasChanged();
        }
        //Alex, add new top priority 
        async void AddTopPriority()
        {
            await GetMissedTopPriorityActions();
            if (missedTopPriorityActions != null && missedTopPriorityActions.Any())
            {
                showAddTopPriority = true;
                showAddNewAction = false;
                showAddStepFields = false;
            }
            else
            {
                toastService.ShowWarning("Top Priority Action Limit Reached: No more Top Priority Actions are available.");
            }
            StateHasChanged();
            if (showAddTopPriority)
            {
                await Task.Delay(100);
                await JSRuntime.InvokeVoidAsync("scrollToElement", "PriorityActionSelect");
                await JSRuntime.InvokeVoidAsync("setFocusOnElement", "PriorityActionSelect");

            }
            //showAddTopPriority = true;
        }
        /// <summary>
        /// in old code GetMissingTopPriorityActions
        /// Get the actions list these can be asociated (or added) to plan from Modulw level
        /// </summary>
        /// <returns></returns>
        protected async Task GetMissedTopPriorityActions()
        {
            try
            {
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;

                var t = indexID.Value;

                missedTopPriorityActions = await httpClient.MissedTopPriorityActionsAsync(EditionID.Value, teamID, indexID.Value);
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error Getting Top Priority Action ";
                    toastService.ShowError(message);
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


        void OnSelect(ChangeEventArgs e)
        {
            string[] values = e.Value.ToString().Split(':');
            if (values.Length == 2 && int.TryParse(values[0], out int selectedActionNumber) && int.TryParse(values[1], out int selectedModuleId))
            {
                SelectedTopPriorityActionNumber = selectedActionNumber;
                disableAddTopPriorityActionButtons = (SelectedTopPriorityActionNumber == 0);

                if (missedTopPriorityActions != null && missedTopPriorityActions.Any())
                {
                    selectedTopPriorityAction = missedTopPriorityActions
                        .Where(x => x.ActionNo == selectedActionNumber && x.ModuleId == selectedModuleId)
                        .FirstOrDefault();
                }
            }
            else
            {
                // Handle invalid value
                SelectedTopPriorityActionNumber = 0;
                disableAddTopPriorityActionButtons = true;
                selectedTopPriorityAction = null;
            }
        }
        /// <summary>
        /// PlaceHolder for now
        /// will use usp_Add_Actions_To_Plan_For_Improvement
        /// Need new object in API to hold ModuleId ActionNumber
        /// 
        /// </summary>
        /// <param name="none"></param>
        /// use SelectedTopPriorityActionNumber to get selectedTopPriorityAction
        /// <returns></returns>
        protected async Task SaveModuleAction()
        {
            if (selectedTopPriorityAction != null)
            {
                //custom metrics interaction invoke SHI | action-added | Plan | {actiontype}
                string customMetricString = $"SHI |  action-added | Plan | priorityaction";
                await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);

                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                // Could be for each
                ActionModule actionModule = new ActionModule
                {
                    ModuleId = selectedTopPriorityAction.ModuleId,
                    ActionNo = selectedTopPriorityAction.ActionNo,
                };
                ICollection<ActionModule> actionModulesToAdd = new List<ActionModule>();
                actionModulesToAdd.Add(actionModule);

                PriorityActionAddDTO priorityActionAdd = new PriorityActionAddDTO
                {
                    EditionId = EditionID.Value,
                    TeamId = teamID,
                    TeamIndexId = indexID.Value,
                    ActionModules = actionModulesToAdd
                };
                int intResult = await httpClient.AddPriorityAction(0, priorityActionAdd);
                // Need to reload
                isActionViewMode = true;
                isActionAddMode = false;   // ???
                showAddNewAction = false;
                showAddTopPriority = false;
                await LoadActionsData();
                StateHasChanged();

            }
            else
            {
                // error Select an Action
            }
        }
        /// <summary>
        /// Trying to re use form Scorecaed
        /// </summary>
        /// <param name="actionItem"></param>
        /// <returns></returns>
        protected async Task SaveAction(PlanAction actionItem)
        {
            try
            {
                //custom metrics interaction invoke SHI | action-added | Plan | {actiontype}
                string customMetricString = $"SHI |  action-added | Plan | newaction ";
                await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);

                message = string.Empty;
                if (string.IsNullOrEmpty(actionItem.ActionText.Trim()))
                {
                    message = "Please add Action name";
                    toastService.ShowError(message);
                    return;
                }
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;

                ActionAddEditDTO? actionAddEditDTO = null;
                actionAddEditDTO = new ActionAddEditDTO
                {
                    ActionNo = 0,
                    ActionText = actionItem.ActionText,
                    Committment = 0,
                    Cost = 0,
                    Feasibility = 0,
                    Importance = 0,
                    Priority = false,
                    Time = 0,
                    EditionId = EditionID.Value,
                    TeamId = teamID,
                    ModuleId = (int)actionItem.ModuleId,
                    TeamIndexId = indexID.Value,
                    WeaknessDTOs = null,
                    PageSrc = "P"
                };
                var result = await httpClient.TeamIndexModuleActionsPOSTAsync(actionAddEditDTO);
                isActionViewMode = true;
                isActionAddMode = false;   // ???
                showAddNewAction = false;
                await LoadActionsData();
                StateHasChanged();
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
        protected void CancelEditAction()
        {
            showAddNewAction = false;
            isActionEditMode = false;
            showAddTopPriority = false;
        }
        void EditAction(PlanAction ActionToEdit)
        {
            editAction = ActionToEdit;
            // use it in SaveAction, but bind before
            isActionEditMode = true;
            showAddNewAction = false;
            // can be more to hide show
        }
        /// <summary>
        /// ModuleId = 0 for regular acction, but  could be differnt for Add priority module actoin
        /// </summary>
        /// <returns></returns>
        protected async Task LoadAddActionData()
        {
            int intNextNumber = await GetNextActionNumberAsync();
            editAction = new PlanAction
            {
                ActionNumber = 0,
                ActionText = string.Empty,
                ActionDisplayText = "Action " + intNextNumber,
                ActionSteps = null,
                ModuleId = 0

            };
            showAddTopPriority = false;
            showAddNewAction = true;
            showAddStepFields = false;

            StateHasChanged();
            if (showAddNewAction)
            {
                await Task.Delay(100);
                await JSRuntime.InvokeVoidAsync("scrollToElement", "Name");
                await JSRuntime.InvokeVoidAsync("setFocusOnElement", "Name");

            }
        }
        protected async Task<int> GetNextActionNumberAsync()
        {
            if (planActionsVM == null)
            {
                await LoadActionsData();
            }
            return planActionsVM.Count() + 1;
        }
        protected async Task LoadActionsData()
        {
            try
            {
                var t = indexID.Value;
                planActionsVM.Clear();
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                // Hide to PDF
                HideExportPdf = true;
                PlanActionStep actionStep;
                // Just get raw data for filtering:
                //
                teamIndexModuleActionSteps = null;
                teamIndexModuleActionSteps = await httpClient.TeamIndexModuleActionStepsAllAsync(EditionID.Value, teamID, indexID.Value);
                List<PlanActionStep> actionSteps = new List<PlanActionStep>();
                if (teamIndexModuleActionSteps != null && teamIndexModuleActionSteps.Any())
                {
                    IEnumerable<TeamIndexModuleActionStepDTO> distinctActions = teamIndexModuleActionSteps.DistinctBy(x => x.ActionNumber).ToList();
                    if (distinctActions != null && distinctActions.Any())
                    {
                        // Show to PDF
                        HideExportPdf = false;

                        foreach (var action in distinctActions)
                        {
                            // Add PlanAction to view model?
                            PlanAction planAction = new PlanAction
                            {
                                //ActionNumber = (byte)action.ActionNumber,
                                ActionNumber = (byte)action.ActionNo,
                                ActionText = action.ActionText,
                                ModuleId = (byte?)action.ModuleId,
                                ActionDisplayText = "Action " + action.ActionNumber.ToString(),

                            };


                            planActionsVM.Add(planAction);
                        }
                        // Check if any steps by ActionNumber before adding
                        if (planActionsVM != null && planActionsVM.Any())
                        {
                            foreach (var planAction in planActionsVM)
                            {
                                byte currentActionNumber = planAction.ActionNumber;
                                byte curremtModuleId = (byte)planAction.ModuleId;
                                IEnumerable<TeamIndexModuleActionStepDTO> singleActionSteps = teamIndexModuleActionSteps.Where(x => x.ActionNo == currentActionNumber & x.ModuleId == curremtModuleId).ToList();
                                if (singleActionSteps != null && singleActionSteps.Any())
                                {
                                    actionSteps = new List<PlanActionStep>();
                                    foreach (TeamIndexModuleActionStepDTO step in singleActionSteps)
                                    {
                                        if (step.Step != null)
                                        {
                                            // we have Step
                                            actionStep = new PlanActionStep
                                            {
                                                StepNumber = (byte?)step.Step,
                                                StepText = step.StepText,
                                                StepDate = step.WhenDt,
                                                ByWhom = step.ByWhom,
                                                ModuleId = (byte?)step.ModuleId,
                                                RelatedActionNumber = (byte)step.ActionNo

                                            };
                                            actionSteps.Add(actionStep);
                                            planAction.ActionSteps = actionSteps;
                                            if (actionSteps.Count == 10)
                                            {
                                                planAction.hideAddStepButton = true;
                                            }
                                        }
                                    }
                                }

                            }

                        }
                    }
                    hideAddActionButtons = (planActionsVM.Count >= 5 ? true : false);

                    // disable Add top priority:                  

                }
                else
                {
                    hideAddActionButtons = false;
                    hideAddActionButtons = false;
                    // disable Add top priority:


                }
                //disableAddTopPriority
                await GetMissedTopPriorityActions();
                if (missedTopPriorityActions != null && missedTopPriorityActions.Any())
                {
                    disableAddTopPriority = false;
                }
                else
                {
                    disableAddTopPriority = true;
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

                    //navManager.NavigateTo("/SHIOptions/NewSHI");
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
        //protected List<PlanActionStep> GetActionSteps(int ActuionNumber)
        //{
        //    List<PlanActionStep> returnSteps = new List<PlanActionStep>();

        //}
        protected override async Task OnInitializedAsync()
        {
            teamID = GetTeamId();
            try
            {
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
            await CheckReadOnly().ConfigureAwait(false);
            await LoadActionsData();

            await base.OnInitializedAsync();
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

                    if (IsReadOnly)
                    {
                        readonlyString = "Below you will find a summary of your team's 3-5 selected actions (if any) for this assessment, including: planned steps, responsible party, and target completion dates";
                    }
                    else
                    {
                        readonlyString = " The top priority actions you listed for each module appear below. Based on your overall\r\n                    scorecard, edit, delete, or add actions to create a plan for improvement.\r\n                    The team should select three to five actions to take over the next school year.\r\n <br /> A maximum of five actions is allowed - delete one of your five selections to add another.";
                    }

                }
            }

        }
        protected override async Task OnParametersSetAsync()
        {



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

        int? currentEditAction = null;

        void ToggleEdit(PlanAction action) //toggle edit for action
        {
            currentEditAction = action.ActionNumber;
            isEditing = true;
            currentlyEditedStep = null;
            isActionEditMode = !isActionEditMode;
        }

        protected async Task SaveEditAsync(PlanAction action) // save edit for action
        {
            // Logic to save the changes...
            isEditing = false;
            try
            {
                // same as Save new, but action number shoilf be from action.ActionNumber
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                ActionAddEditDTO? actionAddEditDTO = null;

                actionAddEditDTO = new ActionAddEditDTO
                {
                    ActionNo = action.ActionNumber,
                    ActionText = action.ActionText,
                    Committment = 0,
                    Cost = 0,
                    Feasibility = 0,
                    Importance = 0,
                    Priority = false,
                    Time = 0,
                    EditionId = EditionID.Value,
                    TeamId = teamID,
                    ModuleId = (int)action.ModuleId,
                    TeamIndexId = indexID.Value,
                    WeaknessDTOs = null,
                    PageSrc = "P"
                };
                //var res = await httpClient.TeamIndexModuleActionsPOSTAsync(actionAddEditDTO);
                await httpClient.TeamIndexModuleActionsPUTAsync(action.ActionNumber, actionAddEditDTO);

                isActionViewMode = true;
                isActionAddMode = false;   // ???
                currentEditAction = null; //reset back to normal view 
                showAddNewAction = false;
                await LoadActionsData();
                //StateHasChanged();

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
                    message = ex.Message;
                }

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            isActionEditMode = false;
        }

        //cancel edit for action plan
        void CancelEdit(PlanAction action)
        {
            isEditing = false;
            isActionEditMode = false;
            currentEditAction = null; //reset back to normal view 

        }


        // Variable to keep track of the currently edited step
        PlanActionStep? currentlyEditedStep = null;
        PlanActionStep? originalStep = null;



        //toggle edit UI for current existing step(s)
        void ToggleEdit(PlanActionStep step)
        {
            isEditing = true;
            currentEditAction = null; //ensure action description is view mode
            resetCurrentlyEditedUI();
            ClearNewStepFields();
            if (currentlyEditedStep != null) //toggle single
            {
                CancelEditAsync(currentlyEditedStep);
            }

            currentlyEditedStep = step;
            originalStep = step.CloneActionStep();
            isStepsEditMode = !isStepsEditMode;

        }

        //save edit for current existing step(s)
        protected async Task SaveEditStep(PlanActionStep step)
        {
            isSaving = true;
            isEditing = false;
            try
            {
                // Validate
                message = string.Empty;
                if (string.IsNullOrEmpty(step.StepText.Trim()))
                {
                    message = "Please add step text ";
                    return;
                }
                if (string.IsNullOrEmpty(step.ByWhom.Trim()))
                {
                    message = "Please add By whom ";
                    return;
                }
                if (string.IsNullOrEmpty(step.StepDate.ToString().Trim()))
                {
                    message = "Please add Date ";
                    return;
                }
                // DB Call to save
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                TeamIndexModuleActionStepDTO actionStepDTO = new TeamIndexModuleActionStepDTO
                {
                    ActionNo = step.RelatedActionNumber,
                    EditionId = EditionID.Value,
                    TeamId = teamID,
                    TeamIndexId = indexID.Value,
                    ModuleId = (int)step.ModuleId,
                    Step = step.StepNumber,
                    StepText = step.StepText,
                    ByWhom = step.ByWhom,
                    WhenDt = step.StepDate

                };

                await httpClient.TeamIndexModuleActionStepsPUTAsync((int)step.StepNumber, actionStepDTO);
                toastService.ShowSuccess("Action Saved Successfully");
                isSaving = false;
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error Edit Step ";
                    toastService.ShowError(message);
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

            //set Edit step view back to View only
            isStepsEditMode = false;
            isActionViewMode = true;
            currentlyEditedStep = null;

            isActionAddMode = false;   // ???
            showAddNewAction = false;
            await LoadActionsData();

        }

        async Task CancelEditAsync(PlanActionStep step) // cancel edit for steps
        {
            isStepsEditMode = false;
            isEditing = false; ;
            //reset
            if (originalStep != null && !step.Equals(originalStep))
            {
                // Restore the properties of the step from the originalStep
                step.RestoreActionStep(originalStep);
            }
        }

        int currentlyEditedActionNumber = -1;
        int? currentEditedModuleIdNumber = -1;


        //add new step
        private async Task addStep(PlanAction action)
        {
            isStepsEditMode = false;
            currentlyEditedActionNumber = action.ActionNumber;
            currentEditedModuleIdNumber = action.ModuleId;

            if (action.ActionNumber == currentlyEditedActionNumber && action.ModuleId == currentEditedModuleIdNumber)
            {
                ClearNewStepFields();
            }
            await JSRuntime.InvokeVoidAsync("setFocusOnElementQuery", ".newStepText");

        }

        void resetCurrentlyEditedUI()
        {
            currentlyEditedActionNumber = -1; // Reset the currently edited action
            currentEditedModuleIdNumber = -1;
        }

        //cancel new step
        void cancelSteps(PlanAction action)
        {
            if (action.ActionNumber == currentlyEditedActionNumber && action.ModuleId == currentEditedModuleIdNumber)
            {
                resetCurrentlyEditedUI();
                ClearNewStepFields();
            }
        }

        //save new step
        protected async Task SaveNewStep(PlanActionStep step, byte actionNo, byte? moduleId)
        {
            try
            {
                // Validate
                message = string.Empty;
                if (string.IsNullOrEmpty(step.StepText))
                {
                    message = "Please add step text ";
                    return;
                }
                if (string.IsNullOrEmpty(step.ByWhom))
                {
                    message = "Please add By whom ";
                    return;
                }
                if (string.IsNullOrEmpty(step.StepDate.ToString().Trim()))
                {
                    message = "Please add Date ";
                    return;
                }
                step.RelatedActionNumber = actionNo; //set related action number to object
                step.ModuleId = moduleId;
                // DB Call to save
                //Need new step number, get it form base object

                //PlanAction parentAction = planActionsVM.Where(s => s.ActionNumber == actionNo).FirstOrDefault();
                ////int NextStepNumber = 0;
                //byte currentModuleID = 0;
                //if (parentAction != null)
                //{
                //    currentModuleID = (byte)parentAction.ModuleId;
                //}
                // Need module ID
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                TeamIndexModuleActionStepDTO actionStepDTO = new TeamIndexModuleActionStepDTO
                {
                    ActionNo = actionNo,
                    EditionId = EditionID.Value,
                    TeamId = teamID,
                    TeamIndexId = indexID.Value,
                    ModuleId = (int)moduleId.Value,
                    Step = 0,
                    StepText = step.StepText,
                    ByWhom = step.ByWhom,
                    WhenDt = step.StepDate

                };
                var result = await httpClient.TeamIndexModuleActionStepsPOSTAsync(actionStepDTO);

                //clear input fields
                ClearNewStepFields();

                isStepsEditMode = false;
                isActionViewMode = true;
                isActionAddMode = false;   // ???
                showAddNewAction = false;
                showAddStepFields = false;
                await LoadActionsData();
                resetCurrentlyEditedUI();
                StateHasChanged();
                toastService.ShowSuccess("Action Step Created Successfully");
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "Error Edit Step ";
                    toastService.ShowError(message);
                }
                else
                {
                    message = ex.Message;
                    toastService.ShowError(message);
                }

            }
            catch (Exception e)
            {
                message = e.Message;
                toastService.ShowError(message);
            }

        }

        void ClearNewStepFields()
        {
            planActionStep = new PlanActionStep(); // reset planActionStep for next entry
        }

        /// Delete step, actual api call is in the PlanStepDelete.razor.cs page
        protected void OpenDeleteModal(PlanActionStep _planActionStep, int _teamId, int? _indexId, string actionText)
        {
            PlanStepDelete.ShowDeleteModal(_planActionStep, _teamId, _indexId, actionText);
        }

        //delete action 
        protected void OpenActionDeleteModal(PlanAction _planAction, int _teamId, int? _indexId)
        {
            PlanActionDelete.ShowDeleteModal(_planAction, _teamId, _indexId);
        }

        public async Task HandleCloseDialogBoxEventCB()
        {
            planActionsVM.Clear();
            await LoadActionsData();
            StateHasChanged();
        }



        public async Task HandleDeleteAction(PlanAction actionToDelete)
        {
            try
            {
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;
                int actionNumber = actionToDelete.ActionNumber;
                int moduleId = (int)actionToDelete.ModuleId;
                int teamIndexId = indexID.Value;
                string strSource = "P";
                await httpClient.TeamIndexModuleActionsDELETEAsync(EditionID.Value, TeamId.Value, actionNumber, moduleId, teamIndexId, strSource);
                // close dialog, etc


            }
            catch (Exception)
            {

                throw;
            }
        }

        //JS Section
        //Client side event to disable the save button if the required fields are empty
        private async Task UpdateInput(ChangeEventArgs e)
        {
            //selector 
            string stepTextSelector = ".stepText";
            string byWhomSelector = ".byWhom";
            string stepDateSelector = ".stepDate";
            string buttonSelector = ".saveBtn";

            await JSRuntime.InvokeVoidAsync("disableBtn", stepTextSelector, byWhomSelector, stepDateSelector, buttonSelector); //hide save button
        }
        private async Task SaveToPdf()
        {
            //custom metrics interaction invoke SHI | save-export | [File Type] | [Location]
            string customMetricString = $" SHI | save-export | PDF | PlanforImprov ";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            await JSRuntime.InvokeVoidAsync("SaveToPdf");
        }

        private void ScrollToTop()
        {
            JSRuntime.InvokeVoidAsync("window.scrollTo", 0, 0);
        }

    }

}
