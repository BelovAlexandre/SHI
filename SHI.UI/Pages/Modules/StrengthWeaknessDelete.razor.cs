using Microsoft.JSInterop;
using SHI.UI.Services.Base;

namespace SHI.UI.Pages.Modules
{
    public partial class StrengthWeaknessDelete
    {
        private string message = string.Empty;
        public bool ShowModal { get; set; }
        private string teamName = string.Empty;
        private string typeOfModule = string.Empty;
        private int EditionId;
        private int TeamId;
        private int ModuleID;
        private int StrengthOrWeaknessNumber;
        private int indexID;
        private string ModalString;
        private DotNetObjectReference<StrengthWeaknessDelete> dotNetHelper;

        protected override async Task OnInitializedAsync()
        {
            dotNetHelper = DotNetObjectReference.Create(this);
            await base.OnInitializedAsync();
        }

        private async Task HandleDelete()
        {
            try
            {
                if (typeOfModule.ToLower() == "strength")
                {
                    // When ready for delete Strength, uncomment to test
                    await httpClient.TeamIndexModuleStrengthsDELETEAsync(EditionId, TeamId, ModuleID, StrengthOrWeaknessNumber, indexID);
                }
                else
                {
                    // When ready for delete Weakness, uncomment to test
                    await httpClient.TeamIndexModuleWeaknessesDELETEAsync(EditionId, TeamId, ModuleID, StrengthOrWeaknessNumber, indexID);
                }

                await CloseDialogBoxEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess($"{typeOfModule} was successfully deleted");
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    await CloseDialogBoxEventCB.InvokeAsync(true);
                    ShowModal = false;
                    StateHasChanged();
                    toastService.ShowSuccess($"{typeOfModule} was successfully deleted");
                }
                else
                {
                    await CloseDialogBoxEventCB.InvokeAsync(true);
                    ShowModal = false;
                    toastService.ShowError($"Oops! Something went wrong, please refresh and try again: {ex.Message}");

                    if (ex.StatusCode == 500)
                    {
                        message = "Unable to delete item due to association with an Action.";
                    }
                    else
                    {
                        message = ex.Message;
                    }

                }
            }
            catch (Exception ex)
            {
                StateHasChanged();
                toastService.ShowError($"Oops! Something went wrong, please refresh and try again: {ex.Message}");

                message = ex.Message;
            }
        }

        public async Task ShowDeleteModal(string _typeOfModule, int _strengthOrWeaknessNo, string _description, int _editionId, int _teamId, int _moduleId, int _indexId, string _modalString)
        {
            //setting parameters 
            ShowModal = true;
            typeOfModule = _typeOfModule;
            EditionId = _editionId;
            TeamId = _teamId;
            ModuleID = _moduleId;
            StrengthOrWeaknessNumber = _strengthOrWeaknessNo;
            indexID = _indexId;
            ModalString = _modalString;
            messageAreYouSure = $"Are you sure you want to delete <strong>{_typeOfModule.ToLower()} #{_strengthOrWeaknessNo}: {_description}</strong>?";
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.setFocusTrap", dotNetHelper, "CloseStrengthWeaknessDeleteModal"); //set focus for modal 508
        }

        [JSInvokable]
        public async Task CloseStrengthWeaknessDeleteModal()
        {
            ShowModal = false;
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.removeFocusTrap", ModalString); //set focus for modal after closing, 508

        }
    }
}
