using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Services.Base;
namespace SHI.UI.Pages.Plan
{
    public partial class PlanActionDelete
    {
        //private string title = "DPH  SHI |  Delete Step | CDC";
        string message = string.Empty;
        protected SessionSHI? sessionSHI = new SessionSHI();
        public bool ShowModal { get; set; }
        int? indexID;
        int TeamId;
        int? EditionID;
        PlanAction planAction;
        private DotNetObjectReference<PlanActionDelete> dotNetHelper;

        protected override async Task OnInitializedAsync()
        {
            dotNetHelper = DotNetObjectReference.Create(this);
            await base.OnInitializedAsync();
        }

        private async Task HandleDelete()
        {
            try
            {
                sessionSHI = await httpClient.GetSessionSHIByTeamID(TeamId);
                EditionID = sessionSHI.EditionId;
                int actionNumber = planAction.ActionNumber;
                int moduleId = (int)planAction.ModuleId;
                int teamIndexId = indexID.Value;
                string strSource = "P";
                await httpClient.TeamIndexModuleActionsDELETEAsync(EditionID.Value, TeamId, actionNumber, moduleId, teamIndexId, strSource);

                await CloseDialogBoxEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess(string.Format("{0} was successfully deleted", planAction.ActionDisplayText));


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

        public async Task ShowDeleteModal(PlanAction _planAction, int _teamId, int? _indexId)
        {
            ShowModal = true;
            planAction = _planAction;
            indexID = _indexId;
            TeamId = _teamId;
            messageAreYouSure = "Are you sure you want to delete Action <strong>" + planAction.ActionDisplayText + "</strong>?";
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.setFocusTrap", dotNetHelper, "CloseDeleteActionModal"); //set focus for modal 508

        }

        [JSInvokable]
        public async Task CloseDeleteActionModal()
        {
            ShowModal = false;
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.removeFocusTrap", $"shiActionModal{planAction.ActionDisplayText.Replace(" ", "")}btn"); //set focus for modal after closing, 508
        }

    }
}