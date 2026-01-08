using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SHI.UI.Services.Base;

namespace SHI.UI.Pages.SHIOptions
{
    public partial class SHIDelete
    {
        string message = string.Empty;
        string teamName = string.Empty;
        int shiId;
        public bool ShowModal { get; set; }
        [Parameter] public string ModalId { get; set; }
        private DotNetObjectReference<SHIDelete> dotNetHelper;

        protected override async Task OnInitializedAsync()
        {
            dotNetHelper = DotNetObjectReference.Create(this);
            await base.OnInitializedAsync();
        }

        private async Task HandleDelete()
        {
            try
            {
                //ALEX: Add Delete Call Here, use shiId for delete parameter
                await httpClient.TeamIndexesDELETEAsync(shiId);

                await CloseDialogBoxEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess(string.Format("{0} was successfully deleted", teamName));
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    ShowModal = false;
                    StateHasChanged();
                    toastService.ShowSuccess(string.Format("{0} was successfully deleted", teamName));
                }
                else
                {
                    toastService.ShowError(string.Format("Oops! Something went wrong, please refresh and try again {0}", ex.Message));
                    message = ex.Message;
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError(string.Format("Oops! Something went wrong, please refresh and try again {0}", ex.Message));
                message = ex.Message;
            }
        }

        public async Task ShowDeleteModal(int _shiID, string _teamName)
        {
            ShowModal = true;
            messageAreYouSure = $"Are you sure you want to delete <strong>{_teamName}</strong>?";
            teamName = _teamName;
            shiId = _shiID;
            ModalId = "shiDeleteModal" + teamName.Replace(" ", "");
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.setFocusTrap", dotNetHelper, "CloseDeleteModal"); //set focus for modal 508

        }

        [JSInvokable]
        public async Task CloseDeleteModal()
        {
            ModalId = "shiDeleteModal" + dotNetHelper.Value.teamName.Replace(" ", "");
            ShowModal = false;
            StateHasChanged();
            await JSRuntime.InvokeVoidAsync("modalFocusTrap.removeFocusTrap", ModalId + "btn"); //set focus for modal after closing, 508
        }

    }
}
