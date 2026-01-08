using Microsoft.AspNetCore.Components;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using System.Timers;

namespace SHI.UI.Shared
{
    public partial class Survey
    {
        string message = string.Empty;
        //private string title = "DASH SHI | SHI Survey | CDC";
        protected List<LkuSatisfactionStatus>? lstSatisfactions;

        // Flag to control modal visibility
        protected bool IsModalVisible { get; set; } = false;

        // Timer for displaying the survey after initial load and after cancel
        private System.Timers.Timer? surveyTimer;

        // Constants for timer intervals
        private int TIMER_INTERVAL_MS => Configuration.GetValue<int>("Survey_Timer") * 1000; //will be in seconds
        private int CANCEL_DELAY_MS  => Configuration.GetValue<int>("Survey_Timer_Retry") * 1000; //will be in minutes
        private const int STORAGE_EXPIRY_DAYS = 30; // 30 days expiration

        // Storage key for tracking survey responses
        private const string SURVEY_STORAGE_KEY = "SHI_SurveySubmitted";

        // Flag to track survey submission in memory
        private bool surveySubmittedInMemory = false;

        // Inject HttpContextAccessor (kept for backward compatibility)
        [Inject]
        protected IHttpContextAccessor HttpContextAccessor { get; set; } = default!;

        // Local storage service for storing survey submission state
        [Inject]
        protected Blazored.LocalStorage.ILocalStorageService LocalStorage { get; set; } = default!;

        /// <summary>
        /// Survey result to be used for saving
        /// </summary>
        protected SurveyResult? surveyResult = new SurveyResult();

        /// <summary>
        /// Handle cancel action for the survey
        /// </summary>
        public async Task HandleCancel()
        {
            try
            {
                // Get satisfaction options if not already loaded
                if (lstSatisfactions == null)
                {
                    lstSatisfactions = (await httpClient.LkuSatisfactionStatusAsync()).Where(item => item.SatisfactionStatusId > 0).ToList();
                }

                // Hide the modal
                HideModal();

                // Start the timer to show the survey later
                StartSurveyTimerWithDelay(CANCEL_DELAY_MS);

                // Reset the form
                surveyResult = new SurveyResult
                {
                    CreatedDt = DateTime.Now,
                    SatisfactionStatusId = 0,
                    Feedback = string.Empty,
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void StartSurveyTimerWithDelay(int delayMs)
        {
            // Stop existing timer if running
            StopTimer();

            // Create a new timer with the specified delay
            surveyTimer = new System.Timers.Timer(delayMs);
            surveyTimer.Elapsed += SurveyTimer_Elapsed;
            surveyTimer.AutoReset = true; //continue to trigger until user submits
            surveyTimer.Start();
        }

        private async Task HandleSubmit()
        {
            try
            {
                if (surveyResult != null)
                {
                    surveyResult.CreatedDt = DateTime.Now;
                    surveyResult.SatisfactionStatus = null;
                    await httpClient.SurveyResultsPOSTAsync(surveyResult);

                    // Send email notification
                    EmailHelper emailHelper = new EmailHelper(Configuration, httpClient);
                    emailHelper.SendSatisfactionEmail(surveyResult.SatisfactionStatusId, surveyResult.Feedback);

                }

                // Save survey submission state to local storage
                await SaveSurveySubmissionState(true);

                // Hide the modal
                HideModal();

                // Stop all timers - we don't want to show the survey again
                StopTimer();
                // Save to the Databse before reset:
               
                // Reset form for completeness
                surveyResult = new SurveyResult
                {
                    CreatedDt = DateTime.Now,
                    SatisfactionStatusId = 0,
                    Feedback = string.Empty,
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HandleSubmit: {ex.Message}");
                throw;
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Initialize basic data
                lstSatisfactions = (await httpClient.LkuSatisfactionStatusAsync()).Where(item => item.SatisfactionStatusId > 0).ToList();
                surveyResult = new SurveyResult
                {
                    CreatedDt = DateTime.Now,
                    SatisfactionStatusId = 0,
                    Feedback = string.Empty,
                };

                // Check if user already submitted the survey before showing anything
                bool hasSubmitted = await IsSurveyAlreadySubmitted();

                if (hasSubmitted)
                {
                    Console.WriteLine("Survey was previously submitted, not showing");
                    // Don't show the survey and don't initialize any timers
                    IsModalVisible = false;
                    surveyTimer = null; // Ensure no timer is created
                    return; // Exit early
                }

                Console.WriteLine("No previous survey submission found, will show survey after timer");

                // Initialize and start the timer
                InitializeTimer();
                IsModalVisible = false;
                StartSurveyTimer();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in OnInitializedAsync: {ex.Message}");
                throw;
            }
        }

        private void InitializeTimer()
        {
            // Get the configured interval, default to 1 hour if not found or zero
            int intervalMs = TIMER_INTERVAL_MS;
            if (intervalMs <= 0)
            {
                intervalMs = 3600000; // Default to 1 hour (3600 seconds * 1000)
            }

            // Initialize timer with configured interval
            surveyTimer = new System.Timers.Timer(intervalMs);
            surveyTimer.Elapsed += SurveyTimer_Elapsed;
            surveyTimer.AutoReset = false; // Only trigger once
        }

        private async void SurveyTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            // After timer elapsed, show the survey
            await InvokeAsync(async () =>
            {
                // Double-check if the survey has been submitted
                bool hasSubmitted = await IsSurveyAlreadySubmitted();

                if (hasSubmitted)
                {
                    Console.WriteLine("Survey was already submitted, not showing from timer");
                    StopTimer();
                    return;
                }

                Console.WriteLine("Timer elapsed, showing survey");
                ShowModal();
                StateHasChanged();
            });
        }

        private void ShowModal()
        {
            IsModalVisible = true;
        }

        private void HideModal()
        {
            IsModalVisible = false;
        }

        private void StartSurveyTimer()
        {
            // Stop existing timer if running
            StopTimer();

            // Start the timer
            surveyTimer?.Start();
        }

        private void StopTimer()
        {
            surveyTimer?.Stop();
        }

        /// <summary>
        /// Check if survey was already submitted by checking local storage
        /// </summary>
        private async Task<bool> IsSurveyAlreadySubmitted()
        {
            // First check our in-memory flag
            if (surveySubmittedInMemory)
            {
                return true;
            }

            // Then check browser local storage
            try
            {
                if (await LocalStorage.ContainKeyAsync(SURVEY_STORAGE_KEY))
                {
                    var storageData = await LocalStorage.GetItemAsync<SurveySubmissionData>(SURVEY_STORAGE_KEY);

                    // Check if the stored data has expired
                    if (storageData != null)
                    {
                        if (DateTime.Now > storageData.ExpiryDate)
                        {
                            // Data has expired, remove it
                            await LocalStorage.RemoveItemAsync(SURVEY_STORAGE_KEY);
                            Console.WriteLine("Survey data has expired, removed from local storage");
                            return false;
                        }

                        // Data is still valid
                        Console.WriteLine($"Found valid survey submission in local storage, expires: {storageData.ExpiryDate}");
                        return storageData.IsSubmitted;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from local storage: {ex.Message}");

                // Legacy fallback to cookies (can be removed in future versions)
                if (HttpContextAccessor.HttpContext != null)
                {
                    if (HttpContextAccessor.HttpContext.Request.Cookies.TryGetValue(SURVEY_STORAGE_KEY, out string? cookieValue))
                    {
                        return cookieValue == "true";
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Save survey submission state to local storage
        /// </summary>
        private async Task SaveSurveySubmissionState(bool isSubmitted)
        {
            // Set in-memory flag
            surveySubmittedInMemory = isSubmitted;

            // Set in browser local storage with expiration
            try
            {
                // Store both the value and expiration date
                var expiryDate = DateTime.Now.AddDays(STORAGE_EXPIRY_DAYS);
                var storageData = new SurveySubmissionData
                {
                    IsSubmitted = isSubmitted,
                    ExpiryDate = expiryDate
                };

                await LocalStorage.SetItemAsync(SURVEY_STORAGE_KEY, storageData);
                Console.WriteLine($"Survey submission state saved to local storage, expires: {expiryDate}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to local storage: {ex.Message}");
                // If local storage fails, we at least have the in-memory flag
            }
        }

        /// <summary>
        /// Data structure for storing survey submission state with expiration
        /// </summary>
        private class SurveySubmissionData
        {
            public bool IsSubmitted { get; set; }
            public DateTime ExpiryDate { get; set; }
        }

        public void Dispose()
        {
            // Cleanup timer when component is disposed
            surveyTimer?.Dispose();
        }
    }
}