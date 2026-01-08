using AutoMapper;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SHI.UI.Pages.SHIOptions
{
    public partial class NewSHI
    {
        private string title = "DASH SHI | New SHI | CDC";
        string message = string.Empty;

        protected int teamId;
        private Team currentTeam;
        List<TeamEmail> teamEmails = new List<TeamEmail>();
        List<LkuSchoolGradeRead> SchoolGrades = new List<LkuSchoolGradeRead>();
        List<LkuHealthTopicRead> HealthTopics = new List<LkuHealthTopicRead>();
        // Cory, please use SHICreateModel to submit
        private SHICreateDTO? SHICreate;
        // for page
        SHICreateViewModel SHICreateViewModel = new SHICreateViewModel()
        {
            SchoolGradeId = 1,
            IsClone = false,
            SelectedShiID = 0
        };
        private EditContext editContext;

        protected int SelectedShiID = 0;

        protected List<HealthTopicViewModel> healthTopicViewModels = new List<HealthTopicViewModel>();
        List<SHIHistoryItem> HistoryItems = new List<SHIHistoryItem>();

        [Inject] public IJSRuntime JsRuntime { get; set; }
        [Inject] public IMapper mapper { get; set; }


        private void OnTopicToggled(HealthTopicViewModel item, bool isChecked)
        {
            // Optional side effects
            item.IsCheceked = isChecked; // (keeps model consistent if you rely on the handler)
        }
        void OnSelect(ChangeEventArgs e)
        {
            SelectedShiID = int.Parse(e.Value.ToString());
            if (SelectedShiID > 0)
            {
                SetCloneView(SelectedShiID);
            }
        }
        /// <summary>
        /// get HistoryItem from HistoryItems by ID
        /// Make new SHICreateViewModel
        /// set SHI name
        /// Select school level
        /// select HT
        /// DIsable school level and HT
        /// </summary>
        /// <param name="intSelectedSHI"></param>
        protected async void SetCloneView(int intSelectedSHI)
        {
            try
            {
                SHIHistoryItem? newItem = HistoryItems.Where(x => x.TeamIndexId == intSelectedSHI).FirstOrDefault();
                if (newItem != null)
                {
                    //School grade:
                    byte schoolGrade = 0;
                    if (newItem.SchoolGrade.Contains("Elementary"))
                    {
                        schoolGrade = 1;
                    }
                    else
                    {
                        schoolGrade = 2;

                    }
                    SHICreateViewModel.IsClone = true;
                    // enable buton since validation not needed
                    SHICreateViewModel.IsSaveDisabled = false;
                    SHICreateViewModel.SelectedShiID = intSelectedSHI;
                    SHICreateViewModel.SHIName = newItem.IndexName + " Copy";
                    SHICreateViewModel.SchoolGradeId = schoolGrade;
                    if (SHICreateViewModel.HealthTopics != null && SHICreateViewModel.HealthTopics.Any())
                    {
                        SHICreateViewModel.HealthTopics.Clear();
                    }
                    if (!string.IsNullOrEmpty(newItem.HealthTopics))
                    {

                        string arrHealthTopics = string.Join(",", newItem.HealthTopics);
                        // Add all
                        HealthTopics = (List<LkuHealthTopicRead>)await httpClient.GetHealthTopicsRead(1);
                        foreach (LkuHealthTopicRead ht in HealthTopics)
                        {
                            ht.HealthTopicImagePatch = "/images/" + ht.HealthTopicId + ".png";
                        }
                        foreach (LkuHealthTopicRead htr in HealthTopics)
                        {
                            HealthTopicViewModel item = new HealthTopicViewModel
                            {
                                HealthTopicId = htr.HealthTopicId,
                                HealthTopic = htr.HealthTopic,
                                HealthTopicImagePatch = htr.HealthTopicImagePatch,
                                IsCheceked = newItem.HealthTopics.IndexOf(htr.HealthTopicId.ToString(), StringComparison.OrdinalIgnoreCase) >= 0
                            };
                            healthTopicViewModels.Add(item);
                        }
                        SHICreateViewModel.HealthTopics = healthTopicViewModels;

                    }
                    StateHasChanged();


                    //SHICreateViewModel SHICreateViewModel = new SHICreateViewModel()
                    //{
                    //    IsClone = true,
                    //    SelectedShiID = intSelectedSHI,
                    //    SHIName = newItem.IndexName + " Copy",
                    //    SchoolGradeId = schoolGrade,


                    //};
                }
                //await LoadSHIData(newItem.HealthTopics);
                //StateHasChanged();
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
        private async void CheckboxChanged(ChangeEventArgs e)
        {
            // get the checkbox state           
            // Reset the model, base on selected SHE
            var value = e.Value;
            if (value.ToString() == "True")
            {
                // reset model to avoid clear validation
                SHICreateViewModel = new SHICreateViewModel()
                {
                    IsClone = true,
                };
                await LoadSHIData();
                editContext = new EditContext(SHICreateViewModel);
                isClone = true;

                //StateHasChanged();

            }
            else
            {
                isClone = false;
                SHICreateViewModel = new SHICreateViewModel()
                {
                    IsClone = false,
                };
                await LoadSHIData();
                editContext = new EditContext(SHICreateViewModel);
                // New SHICreateViewModel and load data based on Nothing, as now
            }
            StateHasChanged();

        }
        private async Task HandleCreate()
        {
            if (isClone)
            {
                // Basicaly no validation for Clone need to add Name as well, becuae it could be new on

                string strNameToUse = string.Empty;
                if (SHICreateViewModel != null)
                {
                    string strNewName = SHICreateViewModel.SHIName;

                    string strOldName = HistoryItems.FirstOrDefault(i => i.TeamIndexId == SelectedShiID)?.IndexName ?? "Not Found";
                    if (strNewName != strOldName)
                    {
                        strNameToUse = strNewName;
                    }


                }

                await httpClient.CloneTeamIndexAsync(SelectedShiID, strNameToUse);
                // Need New ID and  navManager.NavigateTo("/Modules/Modules/" + shiID);
                HistoryItems = (await httpClient.GetSHIHistoryByTeamID(teamId)).Where(x => x.IsCurrentEdition == true).ToList();
                // select max
                int newId = HistoryItems.Select(i => i.TeamIndexId).DefaultIfEmpty(0).Max();
                navManager.NavigateTo("/Modules/Modules/" + newId);


                return;
            }

            //SHICreateViewModel
            string arrHealthTopics = string.Join(",", SHICreateViewModel.HealthTopics.Where(u => u.IsCheceked == true).Select(u => u.HealthTopicId));

            //custom metrics block because topics are being abbreviated for custom metrics
            string arrHealthTopicsMetrics = string.Join(",", SHICreateViewModel.HealthTopics
                 .Where(u => u.IsCheceked == true)
                 .Select(u => u.HealthTopic))
                 .Replace(" ", "");

            // Create a dictionary to map health topics to their abbreviations
            Dictionary<string, string> healthTopicsAbbreviations = new Dictionary<string, string>
            {
                { "PhysicalActivity", "PhyAct" },
                { "Nutrition", "Nutrition" },
                { "TobaccoUse", "Tobacco" },
                { "Safety", "Safety" },
                { "ChronicHealth Conditions", "Chronichealth" },
                { "SexualHealth", "Sexualhealth" },
                { "AlcoholandOtherDrugs", "Alcoholdrugs" }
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

            string schoolGrade = "Unknown Grade"; // Default value in case the key is not found

            try
            {
                // Try to access the SchoolGrade
                schoolGrade = SchoolGrades[SHICreateViewModel.SchoolGradeId - 1].SchoolGrade;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Log the exception and use the default value
                Console.WriteLine($"Error: {ex.Message} - SchoolGradeId {SHICreateViewModel.SchoolGradeId} is out of range.");
            }
            catch (Exception ex)
            {
                // Log any other exceptions
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }


            //custom metrics interaction invoke
            string customMetricString = $"SHI | newSHI | {schoolGrade} | {metricHealhTopicsResult}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
            //end custom metrics block 

            try
            {
                SHICreate = new SHICreateDTO
                {
                    ShiName = SHICreateViewModel.SHIName,
                    ArrHealthTopics = arrHealthTopics,
                    SchoolGradeId = (byte)SHICreateViewModel.SchoolGradeId,
                    TeamId = teamId
                };

                TeamIndex newTeamIndex = await httpClient.TeamIndexesPOSTAsync(SHICreate);
                int shiID = newTeamIndex.TeamIndexId;

                //redirect
                navManager.NavigateTo("/Modules/Modules/" + shiID);
            }
            catch (ApiException apiEx)
            {

                if (apiEx.StatusCode >= 200 && apiEx.StatusCode <= 299)
                {
                    // ignore
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(apiEx);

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

        protected async Task LoadTeamData()
        {
            currentTeam = await httpClient.TeamsGETAsync(teamId);
            teamName = currentTeam.TeamName;

            List<TeamEmail> emails = new List<TeamEmail>();
            emails = (List<TeamEmail>)await httpClient.GetTeamEmails(teamId);
            List<string> emailsStrings = new List<string>();

            if (emails != null && emails.Any())
            {
                foreach (TeamEmail em in emails)
                {
                    emailsStrings.Add(em.TeamMemberEmail);
                }
                arrTeamEmails = string.Join(",", emailsStrings);
            }
            else
            {
                arrTeamEmails = "N/A";
            }

        }

        protected async Task LoadSHIData()
        {
            ////New requerment -> we need list of all SHI's belongs to team and having IsCurrentEdition
            //// use teamId
            //HistoryItems = (await httpClient.GetSHIHistoryByTeamID(teamId)).Where(x => x.IsCurrentEdition == true).ToList();


            SchoolGrades = (List<LkuSchoolGradeRead>)await httpClient.LkuSchoolGradesAsync();


            HealthTopics = (List<LkuHealthTopicRead>)await httpClient.GetHealthTopicsRead(1);
            // Clear HT 
            if (SHICreateViewModel.HealthTopics != null && SHICreateViewModel.HealthTopics.Any())
            {
                SHICreateViewModel.HealthTopics.Clear();
            }

            foreach (LkuHealthTopicRead ht in HealthTopics)
            {
                ht.HealthTopicImagePatch = "/images/" + ht.HealthTopicId + ".png";
            }

            if (healthTopicViewModels != null && healthTopicViewModels.Any())
            {
                healthTopicViewModels.Clear();
            }

            foreach (LkuHealthTopicRead htr in HealthTopics)
            {
                HealthTopicViewModel item = new HealthTopicViewModel
                {
                    HealthTopicId = htr.HealthTopicId,
                    HealthTopic = htr.HealthTopic,
                    HealthTopicImagePatch = htr.HealthTopicImagePatch,
                    IsCheceked = true,
                };
                healthTopicViewModels.Add(item);
            }

            SHICreateViewModel.SHIName = string.Empty;
            SHICreateViewModel.HealthTopics = healthTopicViewModels;
            StateHasChanged();




        }
        protected override void OnInitialized()
        {

            //

        }
        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);

            // Get all data
            try
            {
                teamId = GetTeamId();
                await LoadTeamData();
                await LoadSHIData();
                //New requerment -> we need list of all SHI's belongs to team and having IsCurrentEdition
                // use teamId
                HistoryItems = (await httpClient.GetSHIHistoryByTeamID(teamId)).Where(x => x.IsCurrentEdition == true).ToList();

                editContext = new EditContext(SHICreateViewModel);

            }
            catch (ApiException ex)
            {

                if (ex.StatusCode >= 200 && ex.StatusCode <= 299)
                {
                    // ignore
                }
                else
                {

                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
            }


        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            //if (firstRender)
            //{
            //    await MetricsService.InvokeMetricsAsync();
            //}

        }
        protected override async Task OnParametersSetAsync()
        {
            isClone = this.IsClone;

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
        private async Task RemoveSpecialCharacters(EventArgs e)
        {
            if (!string.IsNullOrEmpty(SHICreateViewModel.SHIName))
            {
                // Remove special characters, allowing only letters, numbers, and spaces
                string sanitized = Regex.Replace(SHICreateViewModel.SHIName, @"[^a-zA-Z0-9\s]", "");

                // Update the input only if there was a change
                if (sanitized != SHICreateViewModel.SHIName)
                {
                    SHICreateViewModel.SHIName = sanitized;
                    StateHasChanged();
                }
            }
        }


    }
}
