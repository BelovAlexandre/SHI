namespace SHI.UI.Pages.Modules
{
    public partial class Summary
    {
        private string title = "DASH SHI | Summary | CDC";
        string message = string.Empty;

        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Modules/Summary.aspx
            // need ModuleID  usp_Get_Team_By_Team_ID
            // need TeamIndexID
            //usp_GetTeamModuleStrengths_List  and usp_GetTeamModuleWeaknesses_List - review as WPAT
            // API -not ready yet, 

        }
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


        }
    }
}
