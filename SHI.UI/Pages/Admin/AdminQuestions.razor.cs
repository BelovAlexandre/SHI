using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;

namespace SHI.UI.Pages.Admin
{
    public partial class AdminQuestions
    {
        private string title = "DASH SHI Admin| Questions | CDC";
        string message = string.Empty;
        List<Edition> editions = new List<Edition>();
        List<LkuModule> modules = new List<LkuModule>();
        List<LkuSchoolGradeRead> schoolGrades = new List<LkuSchoolGradeRead>();
        AdminQuestionsViewData? pageModel = null;
        List<AdminQuestion>? adminQuestions = null;
        protected int editionSatusID = 0;


        protected override async Task OnInitializedAsync()
        {
            // Set titile - pageTitle using indexID
            // Header of the page SHI 2017 (7th Edition) Question List

            await LoadData();
        }
        protected async Task LoadLookups()
        {


            //Load Modules
            modules = (List<LkuModule>)await httpClient.LkuModulesAllAsync().ConfigureAwait(false);
            // Load SchollLevels
            schoolGrades = (List<LkuSchoolGradeRead>)await httpClient.LkuSchoolGradesAsync().ConfigureAwait(false);


        }
        /// <summary>
        /// Links inAction columne are based on editionSatusID
        /// Only Working Edition - editionSatusID = 2 can adit the question and answer
        /// if  editionSatusID !=2 then display only view link
        /// if  editionSatusID ==2 then display view and edit links
        /// </summary>
        /// <returns></returns>
        protected async Task LoadTable()
        {
            // use pageModel as parameter to get all questions
            adminQuestions = (List<AdminQuestion>?)await httpClient.GetQuestionsList(pageModel.IndexID, pageModel.ModuleId, pageModel.SchoolGradeId).ConfigureAwait(false);

        }
        protected async Task LoadData()
        {
            try
            {
                pageModel = new AdminQuestionsViewData
                {
                    IndexID = (int)indexID
                };
                VwEdition editionData = await httpClient.VwEditionsGETAsync((int)indexID);
                if (editionData != null)
                {
                    pageTitle = editionData.Title + " Question List";
                    editionSatusID = editionData.EditionStatusId;
                }
                else
                {
                    pageTitle = "Question List";
                }

                if (editionSatusID != 2)
                {
                    pageModel.HideEditLink = true;
                }

                await LoadLookups();
                if (pageModel.IndexID != 0)
                {
                    await LoadTable();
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
    }
}

