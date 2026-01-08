using SHI.UI.Services.Base;

namespace SHI.UI.Pages.Modules
{
    public partial class RecommendationDelete
    {
        //private string title = "DASH SHI | Scorecard and Planning | CDC ";
        private string message = string.Empty;
        public bool ShowModal { get; set; }
        private int EditionId;
        private int TeamId;
        private int ModuleID;
        private int indexID;
        private int ActionNo;


        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }

        private async Task HandleDelete()
        {
            try
            {
                //DELETE ACTION
                await httpClient.TeamIndexModuleActionsDELETEAsync(EditionId, TeamId, (int)ActionNo, ModuleID, indexID, "M");
                await CloseRecommendModalEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess($"Action was successfully deleted");
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    await CloseRecommendModalEventCB.InvokeAsync(true);
                    ShowModal = false;
                    StateHasChanged();
                    toastService.ShowSuccess($"Action was successfully deleted");
                }
                else
                {
                    toastService.ShowError($"Oops! Something went wrong, please refresh and try again: {ex.Message}");
                    message = ex.Message;
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Oops! Something went wrong, please refresh and try again: {ex.Message}");
                message = ex.Message;
            }
        }

        public void ShowDeleteModal(int _actionNo, string _description, int _editionId, int _teamId, int _moduleId, int _indexId)
        {
            //setting parameters 
            ShowModal = true;
            ActionNo = _actionNo;
            EditionId = _editionId;
            TeamId = _teamId;
            ModuleID = _moduleId;
            indexID = _indexId;
            messageAreYouSure = $"Are you sure you want to delete <strong>{_description}</strong>?";
            StateHasChanged();
        }

        public void CloseDeleteModal()
        {
            ShowModal = false;
            StateHasChanged();
        }
    }
}
