using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.SHIOptions
{
    public partial class SHIAddHT
    {
        private readonly string title = "DASH SHI Edit | CDC";
        string message = string.Empty;
        public List<HealthTopicViewModel> topicViewModels = new List<HealthTopicViewModel>();
        public int currentTeamID;
        TeamIndex currentSHI;

        public bool ShowModal { get; set; }


        private async Task HandleAddHT()
        {
            // Validate:
            List<HealthTopicViewModel> topicViewModelsSelected = topicViewModels.Where(x => x.IsCheceked == true).ToList();
            if (topicViewModelsSelected.Count == 0)
            {
                message = "Please select at least one Health Topic";
                return;
            }
            string arrHealthTopics = string.Join(",", topicViewModelsSelected.Select(u => u.HealthTopicId));
            // Call to update
            try
            {
                Team currentTeam = await httpClient.TeamsGETAsync(currentTeamID);
                if (currentTeam != null && currentTeam.TeamIndices.Any())
                {
                    currentSHI = currentTeam.TeamIndices.FirstOrDefault();
                }
                SHIUpdateDTO shiUpdateDTO = new SHIUpdateDTO
                {
                    TeamId = currentTeamID,
                    EditionId = currentSHI.EditionId,
                    TeamIndexId = currentSHI.TeamIndexId,
                    ArrHealthTopics = arrHealthTopics,
                };

                await httpClient.TeamIndexesPUTAsync(shiUpdateDTO.EditionId, shiUpdateDTO);
                ///
                await CloseDialogBoxEventCB.InvokeAsync(true);
                ShowModal = false;
                StateHasChanged();
                toastService.ShowSuccess(string.Format("{0} was successfully updated", "Your SHI"));
            }
            catch (ApiException ex)
            {

                //LogError(ex);
                message = NiceMessage.UIMessage;
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
            }


        }
        public void ShowAddHTModal(List<LkuHealthTopicRead> lkuHealthTopics, int teamID)
        {
            currentTeamID = teamID;
            if (topicViewModels != null && topicViewModels.Any())
            {
                topicViewModels.Clear();
            }

            // Populate checkboxes
            HealthTopicViewModel htVM;

            if (lkuHealthTopics != null && lkuHealthTopics.Any())
            {
                foreach (LkuHealthTopicRead item in lkuHealthTopics)
                {
                    htVM = new HealthTopicViewModel
                    {
                        HealthTopicId = item.HealthTopicId,
                        HealthTopic = item.HealthTopic,
                        HealthTopicImagePatch = item.HealthTopicImagePatch,
                        IsCheceked = false
                    };
                    topicViewModels.Add(htVM);

                }
            }

            ShowModal = true;

            StateHasChanged();
        }
        public void CloseAddHTModal()
        {
            ShowModal = false;
            StateHasChanged();
        }
    }


}
