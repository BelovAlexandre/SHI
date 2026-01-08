using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Admin
{
    public partial class QuestionDetailsEdit
    {
        private string title = "DASH SHI Admin| Question Edit | CDC";
        string message = string.Empty;
        List<Edition> editions = new List<Edition>();
        List<LkuModule> modules = new List<LkuModule>();
        List<LkuSchoolGradeRead> schoolGrades = new List<LkuSchoolGradeRead>();
        protected Question? editQuestion;
        protected ICollection<QuestionResponse>? questionResponses;
        protected EditQuestionViewModel editQuestionViewModel = new EditQuestionViewModel();

        protected override async Task OnInitializedAsync()
        {
            // Set titile - pageTitle using indexID
            // Header of the page SHI 2017 (7th Edition) Question List
            int test = EditionId;
            await LoadData();
        }
        /// <summary>
        /// For now only Question and Responces to prove Editor
        /// In future all lookups, etc - save
        /// Reuse on Add new
        /// </summary>
        /// <returns></returns>
        protected async Task LoadData()
        {
            // Lookups:
            //Level (School level) radio
            //Cross cuting - Yes No
            // Health Topics - Checkbox List
            // Modules
            //api/Questions/11037
            //GetAllResponcesAsync/11037/59   QuestionResponse.GetAllResponcesAsync
            try
            {
                editQuestion = await httpClient.QuestionsGETAsync(questionID);
                questionResponses = await (httpClient.GetAllResponcesAsync(questionID, EditionId));
                if (editQuestion != null)
                {
                    editQuestionViewModel = new EditQuestionViewModel
                    {
                        QuestionTytle = editQuestion.Question1,
                        QuestionText = editQuestion.Description,
                        AdditionalInformation = editQuestion.AddlInfo,
                        QuestionExplanation = editQuestion.Explanation

                    };
                    if (questionResponses != null && questionResponses.Any())
                    {
                        editQuestionViewModel.questionResponses = questionResponses;
                    }
                }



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
        protected async Task LoadLookups()
        {


            //Load Modules
            modules = (List<LkuModule>)await httpClient.LkuModulesAllAsync().ConfigureAwait(false);
            // Load SchollLevels
            schoolGrades = (List<LkuSchoolGradeRead>)await httpClient.LkuSchoolGradesAsync().ConfigureAwait(false);

        }
    }
}
