using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Services.Base;

namespace SHI.UI.Pages.Plan
{
    public partial class PlanStepsDelete
    {
        //private string title = "DPH  SHI |  Delete Step | CDC";
        string message = string.Empty;
        protected SessionSHI? sessionSHI = new SessionSHI();
        public bool ShowModal { get; set; }
        int? indexID;
        int teamID;
        int? EditionID;
        string actionText;
        PlanActionStep step;
        private DotNetObjectReference<PlanStepsDelete> dotNetHelper;


        protected override async Task OnInitializedAsync()
        {

            await base.OnInitializedAsync();
        }

        private async Task HandleDelete()
        {
            try
            {
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                EditionID = sessionSHI.EditionId;

                TeamIndexModuleActionStepDTO deleteStep = new TeamIndexModuleActionStepDTO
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
                await httpClient.TeamIndexModuleActionStepsDELETEAsync(step.StepNumber.ToString(), deleteStep);

                await CloseDialogBoxEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess(string.Format("{0} was successfully deleted", deleteStep.StepText));


            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    ShowModal = false;
                    message = "404 Error Delete Step " + ex.Message;
                    toastService.ShowError(message);
                }
                else
                {
                    ShowModal = false;
                    message = "Error Delete Step " + ex.Message;
                    toastService.ShowError(message);
                }

            }
            catch (Exception ex)
            {
                ShowModal = false;
                toastService.ShowError(string.Format("Opps! Something went wrong, please refresh and try again {0}", ex.Message));
                message = ex.Message;
            }
        }

        public async Task ShowDeleteModal(PlanActionStep _planActionStep, int _teamId, int? _indexId, string _actionText)
        {
            ShowModal = true;
            step = _planActionStep;
            indexID = _indexId;
            teamID = _teamId;
            actionText = _actionText;
            messageAreYouSure = "Are you sure you want to delete Step <strong>" + _planActionStep.StepText + "</strong>?";
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.setFocusTrap", dotNetHelper, "CloseDeleteModal"); //set focus for modal 508

        }

        public async Task CloseDeleteModal()
        {
            ShowModal = false;
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.removeFocusTrap", actionText); //set focus for modal after closing, 508
        }
        public void Dispose()
        {
            dotNetHelper?.Dispose();
        }
    }
}
