using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;


namespace SHI.UI.Pages.SHIOptions
{
    public partial class SHIProfile
    {
        private string title = "DASH SHI | SHI Profile | CDC";
        string message = string.Empty;
        protected int teamID;
        private Team currentTeam;
        private TeamIndex currentSHI;
        private List<LkuHealthTopic> healthTopics;
        //private List<LkuHealthTopicRead> healthTopicsRead;
        protected SessionSHI? sessionSHI = new SessionSHI();

        public List<LkuHealthTopicRead>? modelHtAll;
        public List<LkuHealthTopicRead>? modelHtCurrent;
        public List<LkuHealthTopicRead>? modelHtToAdd;
        private List<LkuHealthTopicLight>? healthTopicInUse;
        public List<HealthTopicViewModel> lstTopicViewModel = new List<HealthTopicViewModel>();

        protected List<HealthTopicViewModel> healthTopicViewModels = new List<HealthTopicViewModel>();
        //To save, use folowing, it could be in popup

        public SHIUpdateDTO sHIUpdateDTO = new SHIUpdateDTO();


        protected SHIAddHT? SHIAddHT { get; set; }


        private async Task HandleUpdate()
        {
            // Validate:
            List<HealthTopicViewModel> topicViewModelsSelected = lstTopicViewModel.Where(x => x.IsCheceked == true).ToList();
            if (topicViewModelsSelected.Count == 0)
            {
                message = "Please select at least one Health Topic";
                return;
            }
            string arrHealthTopics = string.Join(",", topicViewModelsSelected.Select(u => u.HealthTopicId));
            // Call to update


            //custom metrics block because topics are being abbreviated for custom metrics
            string arrHealthTopicsMetrics = string.Join(",", topicViewModelsSelected
                 .Where(u => u.IsCheceked == true)
                 .Select(u => u.HealthTopic))
                 .Replace(" ", "");

            // Create a dictionary to map health topics to their abbreviations
            Dictionary<string, string> healthTopicsAbbreviations = new Dictionary<string, string>
            {
                { "Physical Activity", "PhyAct" },
                { "Nutrition", "Nutrition" },
                { "Tobacco Use", "Tobacco" },
                { "Safety", "Safety" },
                { "Chronic Health Conditions", "Chronichealth" },
                { "Sexual Health", "Sexualhealth" },
                { "Alcohol and Other Drugs", "Alcoholdrugs" }
            };

            // Split the original string by commas
            string[] topics = arrHealthTopicsMetrics.Split(',');

            // Create a new list to hold the processed topics
            List<string> processedTopics = new List<string>();

            // Process each topic to replace with the abbreviation if it matches
            foreach (string topic in topics)
            {
                if (healthTopicsAbbreviations.ContainsKey(topic))
                {
                    processedTopics.Add(healthTopicsAbbreviations[topic]);
                }
                else
                {
                    processedTopics.Add(topic);
                }
            }

            // Join the processed topics with spaces
            string metricHealhTopicsResult = string.Join(" ", processedTopics);

            //custom metrics interaction invoke SHI| editprofile | {health topic selections}
            string customMetricString = $"SHI | editProfile | {metricHealhTopicsResult}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            //end custom metrics block 


            try
            {
                Team currentTeam = await httpClient.TeamsGETAsync(teamID);
                if (currentTeam != null && currentTeam.TeamIndices.Any())
                {
                    currentSHI = currentTeam.TeamIndices.Where(t => t.TeamIndexId == CurrentTeamIndexId).FirstOrDefault();
                }
                SHIUpdateDTO shiUpdateDTO = new SHIUpdateDTO
                {
                    TeamId = teamID,
                    EditionId = currentSHI.EditionId,
                    TeamIndexId = currentSHI.TeamIndexId,
                    ArrHealthTopics = arrHealthTopics,
                };
                await httpClient.TeamIndexesPUTAsync(shiUpdateDTO.EditionId, shiUpdateDTO);
                toastService.ShowSuccess(string.Format("{0} was successfully updated", "Your SHI"));
                await Task.Delay(2000);
                navManager.NavigateTo("/default/SHIHome/");

            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 500)
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }

            }
            catch (Exception ex)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = ex.Message;
                    //LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    //LogError(ex);
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(ex);
            }
        }


        protected override void OnInitialized()
        {
            base.OnInitialized();
        }
        protected async Task LoadTeamData()
        {
            currentTeam = await httpClient.TeamsGETAsync(teamID);
            // If nor SHI redirect
            if (currentTeam.TeamIndices != null)
            {
                if (currentTeam.TeamIndices.Count() == 0)
                {
                    navManager.NavigateTo("/SHIOptions/NewSHI", true);
                    return;

                }
            }
            teamName = currentTeam.TeamName;


            // Need team email addresses!
            List<TeamEmail> emails = new List<TeamEmail>();
            emails = (List<TeamEmail>)await httpClient.GetTeamEmails(teamID);
            List<string> emailsStrings = new List<string>();

            if (emails != null && emails.Any())
            {
                foreach (TeamEmail em in emails)
                {
                    emailsStrings.Add(em.TeamMemberEmail);
                }
                teamEmails = string.Join(",", emailsStrings);
            }
            else
            {
                teamEmails = "N/A";
            }
        }

        protected async Task LoadSHIData()
        {
            // to display images we need all HT lists in LkuHealthTopicRead format
            // All:
            healthTopics = (await httpClient.LkuHealthTopicsAsync()).ToList();
            if (healthTopics != null && healthTopics.Any())
            {
                modelHtAll = new List<LkuHealthTopicRead>();
                foreach (LkuHealthTopic ht in healthTopics)
                {
                    LkuHealthTopicRead healthTopicRead = new LkuHealthTopicRead
                    {
                        HealthTopicId = ht.HealthTopicId,
                        HealthTopic = ht.HealthTopic,
                        HealthTopicAbbr = ht.HealthTopicAbbr,
                        HealthTopicImagePatch = "/images/" + ht.HealthTopicId + ".png"

                    };
                    modelHtAll.Add(healthTopicRead);
                }
            }


            /// CURRENT:
            sessionSHI = await httpClient.GetSessionSHIByTeamID(teamID);
            // UI
            shiName = sessionSHI.IndexName;
            CurrentTeamIndexId = sessionSHI.TeamIndexId;
            shiSchoolLevel = sessionSHI.SchoolGrade;

            if (sessionSHI.HealthTopics.Any())
            {
                string strHealtTopics = sessionSHI.HealthTopicIds.ToString();
                /// // All HealthTopics:
                healthTopics = (await httpClient.LkuHealthTopicsAsync()).ToList();
            }


            if (sessionSHI.HealthTopics != null && sessionSHI.HealthTopics.Any())
            {
                healthTopicInUse = (List<LkuHealthTopicLight>)sessionSHI.HealthTopics;
            }
            modelHtCurrent = new List<LkuHealthTopicRead>();




            //// ALL to model:
            if (modelHtAll != null && modelHtAll.Any())
            {

                foreach (LkuHealthTopicRead htr in modelHtAll)
                {
                    HealthTopicViewModel item = new HealthTopicViewModel
                    {
                        HealthTopicId = htr.HealthTopicId,
                        HealthTopic = htr.HealthTopic,
                        HealthTopicImagePatch = htr.HealthTopicImagePatch,
                        IsCheceked = healthTopicInUse.Any(x => x.HealthTopicId == htr.HealthTopicId),
                    };
                    lstTopicViewModel.Add(item);

                }
            }

            //HideTopicLink = false;

            //HideTopicLink = !(healthTopics.Count != modelHtCurrent.Count);


            //UI END

            // CheckBoxes on popup page:


            foreach (LkuHealthTopicRead htr in modelHtCurrent)
            {
                HealthTopicViewModel item = new HealthTopicViewModel
                {
                    HealthTopicId = htr.HealthTopicId,
                    HealthTopic = htr.HealthTopic,
                    HealthTopicImagePatch = htr.HealthTopicImagePatch,
                };
                healthTopicViewModels.Add(item);
            }


            /// Differnce:
            /// Check for Null's
            //if(modelHtToAdd !=null && modelHtToAdd.Any())
            //{
            //    modelHtToAdd.Clear();
            //}

            //modelHtToAdd = modelHtAll.Where(htAll => modelHtCurrent.All(htCurrent => htCurrent.HealthTopicId != htAll.HealthTopicId)).ToList();

        }
        //protected void OpenAddHTModal()
        //{
        //    /// need shiUpdateDTO EditionId TeamId TeamIndexId all from session
        //    /// teamID
        //    SHIAddHT.ShowAddHTModal(modelHtToAdd, teamID);
        //}
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            // poulate SHI data:
            teamID = GetTeamId();
            try
            {
                await LoadTeamData();

                await LoadSHIData();

                string RefNum = currentTeam.ReferenceNumber;

                /// Not sure we need folowing:
                /// For Edit it's never happened

                if (currentTeam.TeamIndices.Any())
                {
                    currentSHI = currentTeam.TeamIndices.FirstOrDefault();
                }
                else
                {
                    currentSHI = new TeamIndex
                    {
                        IndexName = "Your New SHI",
                        EditionId = 0
                    };
                }

                int teamIndexId = currentSHI.TeamIndexId;
                int editionId = currentSHI.EditionId;

                //set checkbox list original state to handle modal
                foreach (var item in lstTopicViewModel)
                {
                    item.OriginalChecked = item.IsCheceked;
                }
                // can make a call and get HealthTopics
                //await base.OnInitializedAsync();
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
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }


            }

        }
        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();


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

        //onchange event for health topics to control the modal message status
        void OnCheckboxChange(HealthTopicViewModel item)
        {
            item.IsCheceked = !item.IsCheceked; // Toggle the checkbox state

            // Logic to determine if the modal should be opened
            bool isAnyChecked = lstTopicViewModel.Any(x => x.IsCheceked);
            bool isAnyUnchecked = lstTopicViewModel.Any(x => !x.IsCheceked && x.OriginalChecked);
            bool isAnyStateChanged = lstTopicViewModel.Any(x => x.IsCheceked != x.OriginalChecked);

            if (isAnyChecked) // Check if all checkboxes are empty
            {
                IsSaveButtonEnabled = true;
                RequiredMessage = "";
            }
            else
            {
                IsSaveButtonEnabled = false;
                RequiredMessage = "*At least one Health Topic is required";
            }
        }

        //open health topics modal base on conditions
        private async Task OpenConditionalModal()
        {
            // Check if any item's state is different from its original state
            bool isAnyStateChanged = lstTopicViewModel.Any(item => item.IsCheceked != item.OriginalChecked);

            if (isAnyStateChanged)
            {
                // Open the modal
                await OpenModal();
            }
            else
            {
                toastService.ShowSuccess(string.Format("Your SHI was successfully saved"));
            }
        }


        private async Task OpenModal()
        {
            await JSRuntime.InvokeVoidAsync("showModal", "confirmModal");
        }
    }
}
