namespace SHI.UI.Shared
{
    public partial class SubModuleNav
    {

        string message = string.Empty;
        string strModuleHref;
        string strOverallHref;
        string strPlanHref;
        string _QuestionId;
        protected string isOldShiValue;


        //TODO: Need to get question ID in session, otherwise when navigating will throw an error
        protected override async Task OnInitializedAsync()
        {
            _QuestionId = await sessionStorage.GetItemAsync<string>("QuestionId");
            isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");

            if (_QuestionId != QuestionId.ToString() && QuestionId != 0)
            {
                _QuestionId = QuestionId.ToString();
            }
            strModuleHref = "/modules/modules/" + indexID;
            strOverallHref = string.Format("Modules/Questions/{0}/{1}/{2}", indexID, ModuleID, _QuestionId);
            strPlanHref = string.Format("/Modules/Scorecard/{0}/{1}", indexID, ModuleID);
        }
        protected override async void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Modules/Modules.aspx
            //await GetEditiondata();
        }

        public void UpdateNav(string? _questionId = null)
        {

            if (_questionId != null)
            {
                _QuestionId = _questionId;
                strOverallHref = $"Modules/Questions/{indexID}/{ModuleID}/{_QuestionId}";
            }
        }
    }
}
