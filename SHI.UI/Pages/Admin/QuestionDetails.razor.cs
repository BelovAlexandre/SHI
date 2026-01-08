using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Admin
{
    public partial class QuestionDetails
    {
        private string title = "DASH SHI Admin| Question Details | CDC";
        protected string message = string.Empty;


        protected Question? viewQuestion;
        protected ICollection<QuestionResponse>? questionResponses;

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }
        protected async Task LoadData()
        {
            try
            {
                viewQuestion = await httpClient.QuestionsGETAsync(questionID);
                questionResponses = await (httpClient.GetAllResponcesAsync(questionID, EditionId));

                //
            }
            catch (ApiException ex)
            {

                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else if (ex.StatusCode == 500)
                {
                    message = NiceMessage.FiveHundredMessage;

                }
                else
                {

                    message = ex.Message;

                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
            }
            catch (Exception e)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = e.Message;

                }
                else
                {
                    message = NiceMessage.UIMessage;
                    StateHasChanged();
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(e);
            }
        }
    }
}
