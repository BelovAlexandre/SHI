using Microsoft.AspNetCore.Components.Web;
using SHI.UI.Helper;
using SHI.UI.Pages;
using SHI.UI.Services.Base;
using System.Security.Claims;

namespace SHI.UI.Shared
{
    public partial class UserProfile
    {
        protected ContactSupport? ContactSupport { get; set; }
        protected SessionSHI? sessionSHI = new SessionSHI();
        protected int teamIndexId;
        protected string alertBannerPDFUrl;
        protected string GlobalAlertMessage;

        readonly IConfiguration _iConfig;
        ConfigValue _configValue = null;
        string showBanner = string.Empty;

        protected void ExportToExcel(MouseEventArgs e)
        {
            string apiLocation = Configuration.GetValue<string>("APPLICATION_URL");
            navManager.NavigateTo(apiLocation + "/api/ToExcel/" + teamIndexId, true);
        }
        protected async Task HideBannerAsync()
        {
            hideBanner = true;
            await sessionStorage.SetItemAsync("hideBanner", "true");
            StateHasChanged();
        }

        protected void OpenContactUs()
        {
            ContactSupport.ShowContactUsAsync();
        }
        protected async override void OnInitialized()
        {

            // Banner:
            _configValue = new ConfigValue(Configuration);
            showBanner = _configValue.show_banner();

            alertBannerPDFUrl = Configuration.GetValue<string>("Banner_PDF_URL");
            GlobalAlertMessage = Configuration.GetValue<string>("GlobalAlertMessage");


            if (showBanner == "true")
            {
                string? strHideBanner = await sessionStorage.GetItemAsync<string>("hideBanner");
                if (!string.IsNullOrEmpty(strHideBanner))
                {
                    hideBanner = true;
                }
                else
                {
                    hideBanner = false;
                }
            }
            else
            {
                hideBanner = true;
            }
            //StateHasChanged();

            isLoggedIn = false;

            if (httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
            {

                TeamId = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role).Value;
                UserName = httpContextAccessor.HttpContext.User.Identity.Name;
                TeamName = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.GivenName).Value;

                if (TeamName.Contains("%2F"))
                {
                    TeamName = TeamName.Replace("%2F", "/");
                }
                //else
                //{
                //    strTeamName = team.TeamName;

                //}

                if (!string.IsNullOrEmpty(UserName))
                {
                    isLoggedIn = true;
                }


            }
            else
            {
                isLoggedIn = false;

                //add routes that we don't want to redirect
                List<string> noRedirectUris = new List<string> { "/default/JoinExisting", "/AccessDenied", "/default/Logout" };
                var currentUri = new Uri(navManager.Uri).AbsolutePath;

                if (noRedirectUris.Contains(currentUri))
                {
                    //no redirect
                }
                else
                {
                    navManager.NavigateTo("/default/login");
                }
            }
            /// Excel
            int teamID = GetTeamId();
            if (isLoggedIn)
            {
                sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
                if (sessionSHI != null)
                {
                    teamIndexId = sessionSHI.TeamIndexId;
                }
            }
            StateHasChanged();
            base.OnInitialized();
        }
        protected int GetTeamId()
        {
            string strTeamId = string.Empty;
            int intReturnTeamId = 0;

            if (httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role) != null)
            {
                if (httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role) != null)
                {
                    strTeamId = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role).Value;
                    {
                        intReturnTeamId = int.Parse(strTeamId);
                    }
                }
            }
            return intReturnTeamId;
        }
    }
}
