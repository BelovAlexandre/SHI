using HtmlAgilityPack;
using Microsoft.JSInterop;
using SHI.UI.Data;
using SHI.UI.Helper;
using SHI.UI.Services.Base;
using SHI.UI.Shared;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Text.RegularExpressions;


namespace SHI.UI.Pages.Modules
{
    public partial class Questions
    {
        private string title = "DASH SHI | Questions | CDC";
        string message = string.Empty;
        QuestionPageHeader? questionPage = null;
        protected int teamId;
        List<LkuHealthTopicRead> healthTopicsAll = new List<LkuHealthTopicRead>();
        //ViewModel
        private QuestionPageViewModel? questionViewModel = new QuestionPageViewModel();
        private string processedContent = "";

        private async Task DoNavigate(string direction)
        {
            switch (direction)
            {
                case (("Prev")):
                    if (questionPage.PreviousQuestionId == null)
                    {
                        break;
                    }
                    else
                    {
                        navManager.NavigateTo("/Modules/Questions/" + TeamIndexID + "/" + ModuleID + "/" + questionPage.PreviousQuestionId);
                        subModuleNavRef.UpdateNav(questionPage.PreviousQuestionId.ToString());
                    }
                    break;

                case (("Exit")):
                    navManager.NavigateTo("/Modules/modules/" + TeamIndexID);
                    // Ask Marta and Lea where to navigate on exit, save not needed
                    break;
                case (("Next")):

                    if (questionPage.NextQuestionId == null)
                    {
                        //custom metrics last question
                        string customMetricString = $"SHI | module-complete  | {ModuleID}";
                        await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
                        navManager.NavigateTo("/Modules/Scorecard/" + TeamIndexID + "/" + ModuleID);
                        break;
                    }
                    else
                    {
                        navManager.NavigateTo("/Modules/Questions/" + TeamIndexID + "/" + ModuleID + "/" + questionPage.NextQuestionId);
                        subModuleNavRef.UpdateNav(questionPage.NextQuestionId.ToString());
                    }
                    break;
            }


        }



        protected async Task SaveResponce(int QuestionID, int QuestionResponseID)
        {
            /// get teamId EditionID
            if (httpClient != null)
            {
                try
                {
                    loaderMsg = "Updating";
                    isUpdatingQuestion = true;
                    QuestionResponseDTO questionResponseDTO = new QuestionResponseDTO
                    {
                        EditionId = EditionID,
                        QuestionId = QuestionID,
                        QuestionResponseId = QuestionResponseID,
                        TeamID = teamId,
                        TeamIndexId = TeamIndexID
                    };
                    var result = await (httpClient.QuestionResponseDTOesAsync(questionResponseDTO)).ConfigureAwait(false);

                    //await Task.Yield();
                    await LoadData();

                }
                catch (ApiException ex)
                {
                    // LOG !!
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);


                }
                catch (Exception ex)
                {
                    string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                    if (strEnvironment == "Development" || strEnvironment == "Local")
                    {
                        message = ex.Message;
                    }
                    else
                    {
                        message = NiceMessage.UIMessage;

                    }
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);

                }
            }
        }

        protected async Task LoadData()
        {
            try
            {
                NextButtonText = "Next Item";
                // Top header:
                teamId = GetTeamId();

                //set questionId into session
                questionPage = await httpClient.GetQuestionPageHeadersAsync(TeamIndexID, ModuleID, QestionId).ConfigureAwait(false);
                if (questionPage != null)
                {
                    string pattern = @"(<ul[^>]*?)style\s*=\s*"".*?""([^>]*>)";
                    string str_style_replacement = @"$1style=""margin-left: 30px;""$2";
                    string question_Description = string.Empty;
                    if (!string.IsNullOrEmpty(questionPage.Description))
                    {
                        question_Description = Regex.Replace(questionPage.Description, pattern, str_style_replacement, RegexOptions.IgnoreCase);
                    }

                    // The pattern looks for the CDC glossary URL followed by an anchor
                    var patternGlossary = @"https?://www\.cdc\.gov/healthyschools/shi/glossary\.htm(#\w+)";
                    var replacement = "/Glossary$1";

                    // Apply the replacement to question_Description so it goes to our interal glossary page
                    question_Description = Regex.Replace(question_Description, patternGlossary, replacement);

                    questionViewModel = new QuestionPageViewModel
                    {

                        ProgressFraction = questionPage.ProgressFraction,
                        Progress = (short)questionPage.Progress,
                        Module = questionPage.Module,
                        EditionID = (short?)questionPage.EditionID,
                        Question = questionPage.Question,
                        //Description = questionPage.Description,
                        Description = "<p class='float-left font-weight-bold mr-2 mb-0'>" + questionPage.QuestionDispOrder + "</p><span id='test'>" + question_Description + "</span>",
                        Explanation = questionPage.Explanation,
                        QuestionHealthTopics = questionPage.QuestionHealthTopics,

                    };
                    //Images
                    if (questionViewModel.QuestionHealthTopics != null && questionViewModel.QuestionHealthTopics.Length > 0)
                    {
                        List<int> listIDs = questionViewModel.QuestionHealthTopics.Split(',').Select(int.Parse).ToList();
                        List<VMimage> imageList = new List<VMimage>();
                        foreach (int iD in listIDs)
                        {
                            VMimage vMimage = new VMimage
                            {
                                ImagePatch = "../images/" + iD + ".png",
                                ImageTitle = await GetImageTitleAsync(iD),
                            };
                            imageList.Add(vMimage);
                        }
                        questionViewModel.vMimages = imageList;
                    }


                    questionViewModel.QuestionPageResponses = (List<QuestionPageResponse>?)questionPage.QuestionPageResponses;

                    qProgressFraction = questionViewModel.ProgressFraction;
                    qProgress = questionViewModel.Progress;
                    Module = questionViewModel.Module;
                    Question = questionViewModel.Question;
                    QuestionDescription = questionViewModel.Description;
                    processedContent = ProcessContent(QuestionDescription, questionPage.QuestionID);
                    Explanation = questionViewModel.Explanation;
                    EditionID = (int)questionViewModel.EditionID;
                    PrevDisabled = questionPage.PreviousQuestionId == null ? true : false;
                    //NextDisabled = questionPage.Progress == 100 ? true : false;
                    //NextDisabled = questionPage.NextQuestionId == null ? true : false;
                    if (questionPage.NextQuestionId == null)
                    {
                        NextButtonText = "Next: Scorecard and Planning Questions";
                    }

                    isUpdatingQuestion = false;
                }
                ;

            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == 404)
                {
                    // will be handeled on UI
                    message = "The question does not have data";
                }
                else
                {
                    message = NiceMessage.FiveHundredMessage;
                    ErrorLogger errorLogger = new ErrorLogger(Configuration);
                    errorLogger.LogError(ex);
                }
                isUpdatingQuestion = false;
            }
            catch (Exception e)
            {
                string? strEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (strEnvironment == "Development" || strEnvironment == "Local")
                {
                    message = e.Message;
                    //LogError(e);
                }
                else
                {
                    message = NiceMessage.UIMessage;
                    //LogError(e);
                }
                ErrorLogger errorLogger = new ErrorLogger(Configuration);
                errorLogger.LogError(e);
                isUpdatingQuestion = false;
            }

        }

        private async Task<string> GetImageTitleAsync(int imageID)
        {
            healthTopicsAll = (await httpClient.GetHealthTopicsRead(1)).ToList();
            string strTitle = string.Empty;
            if (healthTopicsAll != null && healthTopicsAll.Any())
            {
                LkuHealthTopicRead HealthTopic = healthTopicsAll.FirstOrDefault(x => x.HealthTopicId == imageID);
                if (HealthTopic != null)
                {
                    strTitle = HealthTopic.HealthTopic;

                }
            }
            return strTitle;
        }

        private string ProcessContent(string content, int modulestr)
        {
            Console.WriteLine("content original string: ", content);
            // CLEAN THE CONTENT FIRST - Add this at the very beginning
            content = content.Replace("<!--?xml :namespace prefix=o ns=\"urn:schemas-microsoft-com:office:office\" ?-->", "")
                            .Replace("<!--?xml :namespace prefix=w ns=\"urn:schemas-microsoft-com:office:word\" ?-->", "");


            // First, check if content is null or empty
            if (string.IsNullOrEmpty(content))
            {
                return content; // Or handle as deemed appropriate
            }

            // Save the question text at the beginning of processing
            string savedQuestionText = "";
            string savedHeaderText = "";

            // The Question property contains the header/topic, not the actual question
            if (!string.IsNullOrEmpty(Question))
            {
                savedHeaderText = Question; // This is "Essential topics to prevent HIV..."
            }

            // Extract the actual question text from the content
            var doc = new HtmlDocument();
            doc.LoadHtml(content);

            // NEW: Extract the complete question text including all HTML markup
            var testSpan = doc.DocumentNode.SelectSingleNode("//span[@id='test']");
            if (testSpan != null)
            {
                // Get the inner HTML of the test span
                var testSpanContent = testSpan.InnerHtml;

                // Look for content before any NOTE: section
                var noteIndex = testSpanContent.IndexOf("NOTE:", StringComparison.OrdinalIgnoreCase);
                var contentBeforeNote = noteIndex > 0 ? testSpanContent.Substring(0, noteIndex) : testSpanContent;

                // Remove any <p> tags that might contain metadata like question numbers
                var cleanedContent = Regex.Replace(contentBeforeNote, @"<p[^>]*class=['""]float-left[^>]*>.*?</p>", "", RegexOptions.IgnoreCase);

                // Find all question marks in the content
                var questionMatches = Regex.Matches(cleanedContent, @"\?");

                if (questionMatches.Count > 0)
                {
                    // Get the last question mark position (to ensure we get the complete question)
                    var lastQuestionMarkPos = questionMatches[questionMatches.Count - 1].Index;

                    // Extract everything up to and including the last question mark
                    var fullQuestion = cleanedContent.Substring(0, lastQuestionMarkPos + 1);

                    // Clean up the start - remove any opening tags that might be partial
                    fullQuestion = Regex.Replace(fullQuestion, @"^<[^>]*>", "").Trim();

                    // If the question seems too short or doesn't start properly, try to find a better starting point
                    if (fullQuestion.Length < 20 || !Regex.IsMatch(fullQuestion, @"^[A-Z]"))
                    {
                        // Look for common question starters
                        var questionStarters = new[] { "Do ", "Does ", "Is ", "Are ", "Has ", "Have ", "Can ", "Could ", "Should ", "Would ", "Will ", "What ", "When ", "Where ", "Which ", "Who ", "How ", "Why " };

                        foreach (var starter in questionStarters)
                        {
                            var starterIndex = cleanedContent.LastIndexOf(starter, lastQuestionMarkPos, StringComparison.OrdinalIgnoreCase);
                            if (starterIndex >= 0)
                            {
                                fullQuestion = cleanedContent.Substring(starterIndex, lastQuestionMarkPos - starterIndex + 1).Trim();
                                break;
                            }
                        }
                    }

                    savedQuestionText = fullQuestion;
                }
                else
                {
                    // No question mark found, just take the content before NOTE
                    savedQuestionText = cleanedContent.Trim();
                }
            }

            // If we still don't have the question text, try the original approach
            if (string.IsNullOrEmpty(savedQuestionText))
            {
                // Look for any text node containing "?"
                var questionNodes = doc.DocumentNode.SelectNodes("//*[contains(text(), '?')]");
                if (questionNodes != null && questionNodes.Any())
                {
                    foreach (var node in questionNodes)
                    {
                        var text = node.InnerHtml.Trim(); // Use InnerHtml to preserve formatting
                        if (text.Contains("?") && !text.StartsWith("NOTE:"))
                        {
                            savedQuestionText = text;
                            break;
                        }
                    }
                }
            }

            // ****CRITICAL TEMP FIX FOR QUESTION Modules/Questions/60465/1/11009 MODAL TEXT CUT OFF, 7/10/2025*****
            // If you need to refactor, REMOVE this entire block, don't need to refactor it, start fresh
            // Issue: Question text is being cut off in the NOTE modal
            if (modulestr == 11009)
            {
                // Force proper extraction for this specific question before any DOM modifications
                var tempDoc = new HtmlDocument();
                tempDoc.LoadHtml(content); // Use original content, not modified DOM

                var tempTestSpan = tempDoc.DocumentNode.SelectSingleNode("//span[@id='test']");
                if (tempTestSpan != null)
                {
                    var fullContent = tempTestSpan.InnerHtml;

                    // Find where NOTE: starts
                    var noteStartIndex = fullContent.IndexOf("NOTE:", StringComparison.OrdinalIgnoreCase);
                    if (noteStartIndex > 0)
                    {
                        var questionContent = fullContent.Substring(0, noteStartIndex).Trim();

                        // Remove the question number paragraph
                        var cleanedContent = Regex.Replace(questionContent, @"<p[^>]*class=['""]float-left[^>]*>.*?</p>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

                        // Parse and extract text
                        var parseDoc = new HtmlDocument();
                        parseDoc.LoadHtml(cleanedContent);

                        // Get the complete question text
                        var completeQuestionText = parseDoc.DocumentNode.InnerText.Trim();
                        completeQuestionText = Regex.Replace(completeQuestionText, @"\s+", " ");

                        // Override savedQuestionText with the complete question
                        if (completeQuestionText.Contains("Are students provided") && completeQuestionText.Contains("be active?"))
                        {
                            savedQuestionText = completeQuestionText;
                        }
                    }
                }
            }
            // ****END CRITICAL TEMP FIX FOR QUESTION Modules/Questions/60465/1/11009 MODAL TEXT CUT OFF*****

            var tagsToReplace = new List<string> { "div", "span", "p", "table", "ul", "b" };
            int _moduleStr = modulestr;
            int counter = 0; // Counter for unique ID generation

            // Remove all style attributes
            var nodesWithStyle = doc.DocumentNode.SelectNodes("//*[@style]");
            if (nodesWithStyle != null)
            {
                foreach (var nodeWithStyle in nodesWithStyle)
                {
                    nodeWithStyle.Attributes["style"].Remove();
                }
            }

            // Remove all <br> tags
            foreach (var brNode in doc.DocumentNode.SelectNodes("//br") ?? Enumerable.Empty<HtmlNode>())
            {
                brNode.Remove();
            }

            //removing trailing space
            foreach (var node in doc.DocumentNode.SelectNodes("//*[text()[contains(.,'&nbsp;')]]") ?? Enumerable.Empty<HtmlNode>())
            {
                ReplaceNbspWithSpace(node);
            }

            void ReplaceNbspWithSpace(HtmlNode node)
            {
                if (node == null)
                    return;

                // Process all child nodes first
                foreach (var childNode in node.ChildNodes)
                {
                    ReplaceNbspWithSpace(childNode);
                }

                // Replace &nbsp; with a physical space in text nodes
                if (node.NodeType == HtmlNodeType.Text)
                {
                    node.InnerHtml = node.InnerHtml.Replace("&nbsp;", " ");
                }
            }

            // Replace &nbsp; with a physical space in the entire document node
            ReplaceNbspWithSpace(doc.DocumentNode);

            // Remove nodes that only contain &nbsp; or &#8203;
            foreach (var node in doc.DocumentNode.SelectNodes("//*[text()[normalize-space(.)='&nbsp;' or normalize-space(.)='&#8203;' or contains(., '&nbsp;')]]") ?? Enumerable.Empty<HtmlNode>())
            {
                // Check if the node has only &nbsp; or &#8203; as its content (with or without spaces)
                if (node.InnerText.Trim() == "&nbsp;" || node.InnerText.Trim() == "&#8203;")
                {
                    // Additional check if it's the only child or the entire content of the parent is just non-breaking spaces or zero-width spaces
                    if (node.ParentNode != null && (node.ParentNode.ChildNodes.Count == 1 || string.IsNullOrWhiteSpace(node.ParentNode.InnerText.Replace("&nbsp;", "").Replace("&#8203;", ""))))
                    {
                        node.ParentNode.Remove();
                    }
                    else
                    {
                        node.Remove(); // Remove the node itself if not removing the parent
                    }
                }
                // remove nodes that contain one or more &nbsp; but no other text
                else if (node.InnerHtml.Contains("&nbsp;"))
                {
                    // Check if the node contains only &nbsp; and no other text
                    if (string.IsNullOrWhiteSpace(node.InnerText.Replace("&nbsp;", "").Replace("&#8203;", "").Trim()))
                    {
                        node.Remove(); // Remove the node itself
                    }
                }
            }

            // Remove empty <p> or <span> elements
            foreach (var emptyNode in doc.DocumentNode.SelectNodes("//p[not(node())] | //span[not(node())]") ?? Enumerable.Empty<HtmlNode>())
            {
                emptyNode.Remove();
            }

            // Remove <p> or <span> elements that only contain empty child elements
            foreach (var parentNode in doc.DocumentNode.SelectNodes("//p | //span") ?? Enumerable.Empty<HtmlNode>())
            {
                if (parentNode.ChildNodes.All(child => child.Name == "#text" && string.IsNullOrWhiteSpace(child.InnerText) ||
                                                        child.Name == "span" && !child.HasChildNodes))
                {
                    parentNode.Remove();
                }
            }

            // Replace all <dt> and <dl> tags with <div>
            foreach (var dtNode in doc.DocumentNode.SelectNodes("//dt") ?? Enumerable.Empty<HtmlNode>())
            {
                dtNode.Name = "div";
            }

            foreach (var dlNode in doc.DocumentNode.SelectNodes("//dl") ?? Enumerable.Empty<HtmlNode>())
            {
                dlNode.Name = "div";
            }

            //grabbing the question from the text
            HtmlNode firstQuestionParentNode = null;
            var textNodes = doc.DocumentNode.SelectNodes("//text()[contains(., '?')]");
            if (textNodes != null)
            {
                foreach (var textNode in textNodes)
                {
                    if (textNode.InnerHtml.Contains("?"))
                    {
                        firstQuestionParentNode = textNode.ParentNode;
                        if (firstQuestionParentNode != null)
                        {
                            firstQuestionParentNode = firstQuestionParentNode.ParentNode;
                        }
                        break;
                    }
                }
            }

            string firstQuestionContent = firstQuestionParentNode?.InnerHtml ?? "";

            //some of the NOTE has html tags, we need to clean this up so the next block can find the parent node of NOTE: to create the modal
            //if you find other bad formatting and seeing the "NOTE" is still on the UI, modify this block
            var allNodes = doc.DocumentNode.SelectNodes("//*[contains(text(), 'NOTE')]");
            if (allNodes != null)
            {
                foreach (var node in allNodes)
                {
                    if (node.InnerHtml.Contains("NOTE<b>:</b>"))
                    {
                        node.InnerHtml = node.InnerHtml.Replace("NOTE<b>:</b>", "NOTE:");
                    }
                }
            }

            // Process nodes containing "NOTE:" and add class to the direct parent, we are also creating the modal structure here as well by calling the method WrapInModal()
            var noteNodes = doc.DocumentNode.SelectNodes("//*[contains(text(), 'NOTE:')]");
            if (noteNodes != null)
            {
                foreach (var node in noteNodes)
                {
                    var noteHtml = node.InnerHtml.Trim();
                    HtmlNode parentNode;

                    if (node.ParentNode.Name.ToString() == "b")
                    {
                        parentNode = node;
                    }
                    else
                    {
                        parentNode = node.ParentNode;
                    }

                    if (parentNode != null && parentNode.Name != "#document")
                    {
                        noteHtml = parentNode.InnerHtml.Trim();

                        if (noteHtml.Length < 75)
                        {
                            parentNode = parentNode.ParentNode;
                            if (parentNode != null && parentNode.Name != "#document")
                            {
                                noteHtml = parentNode.InnerHtml.Trim();
                            }
                        }

                        var existingClass = parentNode.GetAttributeValue("class", "");
                        if (!existingClass.Contains("mainNoteWrapper"))
                        {
                            // Check if this is the test span (main question content)
                            var testSpanCheck = doc.DocumentNode.SelectSingleNode("//span[@id='test']");
                            bool isTestSpan = parentNode == testSpanCheck;

                            if (isTestSpan)
                            {
                                // For the test span, extract just the NOTE content and leave the rest
                                var allContent = parentNode.InnerHtml;

                                var notePatterns = new[]
                                {
                            @"<p[^>]*>NOTE:.*?</p>",  // NOTE in <p> tag
                            @"<span[^>]*>NOTE:.*?</span>",  // NOTE in <span> tag
                            @"<div[^>]*>NOTE:.*?</div>",  // NOTE in <div> tag
                            @"NOTE:.*?(?=<BR><BR>|$)"  // NOTE followed by <BR><BR> or end of content
                        };
                                Match noteMatch = null;
                                string matchedPattern = "";

                                foreach (var pattern in notePatterns)
                                {
                                    noteMatch = Regex.Match(allContent, pattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);
                                    if (noteMatch.Success)
                                    {
                                        matchedPattern = pattern;
                                        break;
                                    }
                                }
                                if (noteMatch.Success)
                                {
                                    var noteContent = noteMatch.Value;
                                    var contentWithoutNote = allContent.Replace(noteContent, "");

                                    // remove trailing <BR><BR> if it was part of the NOTE structure
                                    if (matchedPattern.Contains("BR><BR>"))
                                    {
                                        contentWithoutNote = contentWithoutNote.Replace("<BR><BR>", "");
                                    }
                                    var modalId = "modal-" + Guid.NewGuid().ToString();

                                    // ****CRITICAL FIX FOR QUESTION 11009 MODAL - Extract complete question text****
                                    // If refactor, delete this entire thing, start fresh. This done because there are lots of malform questions data
                                    // In future release, the note will be on its own column in the dB, when it is there, REMOVE this entire block and add the note to the modal
                                    string questionTextForModal = savedQuestionText;
                                    if (_moduleStr == 11009)
                                    {
                                        // Extract the complete question text specifically for this modal
                                        var tempDoc = new HtmlDocument();
                                        tempDoc.LoadHtml(allContent);
                                        var textBeforeNote = tempDoc.DocumentNode.InnerText;
                                        var noteIdx = textBeforeNote.IndexOf("NOTE:", StringComparison.OrdinalIgnoreCase);
                                        if (noteIdx > 0)
                                        {
                                            questionTextForModal = textBeforeNote.Substring(0, noteIdx).Trim();
                                            questionTextForModal = Regex.Replace(questionTextForModal, @"\s+", " ");
                                            questionTextForModal = Regex.Replace(questionTextForModal, @"^\d+\.\s*", ""); // Remove leading number
                                        }
                                    }
                                    // ****END CRITICAL FIX FOR QUESTION 11009 MODAL****

                                    var modalContent = WrapInModal(noteContent, modalId, savedHeaderText ?? "", questionTextForModal);
                                   
                                    // Replace the span content with: main content + hidden modal + icon
                                    parentNode.InnerHtml = contentWithoutNote +
                                                         $"<div class=\"mainNoteWrapper hide\">{modalContent}</div>" +
                                                         $"<i class=\"fa-circle-info fa-solid ms-1\" style=\"color: #005EA2;\" data-bs-toggle=\"modal\" data-bs-target=\"#{modalId}\"></i>";
                                }
                            }
                            else
                            {
                                // Original logic for other elements
                                parentNode.SetAttributeValue("class", existingClass + (string.IsNullOrEmpty(existingClass) ? "" : " ") + "mainNoteWrapper hide");
                                var modalId = "modal-" + Guid.NewGuid().ToString();
                                var modalContent = WrapInModal(noteHtml.Replace("<span>", "").Replace("</span>", ""), modalId, savedHeaderText ?? "", savedQuestionText);
                                parentNode.InnerHtml = modalContent;
                                parentNode.InnerHtml += $"<i class=\"fa-circle-info fa-solid ms-1\" style=\"color: #005EA2;\" data-bs-toggle=\"modal\" data-bs-target=\"#{modalId}\"></i>";
                            }
                        }
                    }
                }
            }

            // Iterate through specified tags to add unique IDs and process NOTE:
            foreach (var tag in tagsToReplace)
            {
                var nodes = doc.DocumentNode.SelectNodes($"//{tag}");
                if (nodes != null)
                {
                    foreach (var node in nodes)
                    {
                        // Check if the node is a modal by looking for the class "modal"
                        if (!node.HasClass("modal") && !node.HasClass("noteParent"))
                        {
                            // Assign a unique ID for non-modal elements
                            var uniqueId = $"unique-{tag}-{++counter}-{_moduleStr}";
                            node.SetAttributeValue("id", uniqueId);
                        }
                        // For modals, the unique ID is already assigned by the GUID mechanism in ProcessNodes
                    }
                }
            }

            // ****CRITICAL TEMP FIX FOR QUESTION Modules/Questions/60217/2/10932 MISALIGNMENT, 7/9/2025*****
            // If you need to refactor, REMOVE this entire block, don't need to refactor it, start fresh
            string modifiedContentTemp = doc.DocumentNode.OuterHtml;

            // Only fix if we can identify the specific broken pattern
            if (_moduleStr == 10932)
            {
                // Enhanced question extraction for this specific question
                var testSpanForFix = doc.DocumentNode.SelectSingleNode("//span[@id='test']");
                if (testSpanForFix != null)
                {
                    var testSpanContentFix = testSpanForFix.InnerHtml;
                    var noteIndexFix = testSpanContentFix.IndexOf("NOTE:", StringComparison.OrdinalIgnoreCase);
                    var contentBeforeNoteFix = noteIndexFix > 0 ? testSpanContentFix.Substring(0, noteIndexFix) : testSpanContentFix;
                    var cleanedContentFix = Regex.Replace(contentBeforeNoteFix, @"<p[^>]*class=['""]float-left[^>]*>.*?</p>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

                    var questionPatternFix = @"^(.*?\?)\s*(?=<|$)";
                    var questionMatchFix = Regex.Match(cleanedContentFix, questionPatternFix, RegexOptions.Singleline);

                    if (questionMatchFix.Success)
                    {
                        savedQuestionText = questionMatchFix.Groups[1].Value.Trim();
                        savedQuestionText = Regex.Replace(savedQuestionText, @"^[^<]*>", "").Trim();

                        if (savedQuestionText.Length < 50 || !savedQuestionText.Contains("?"))
                        {
                            var tempDocFix = new HtmlDocument();
                            tempDocFix.LoadHtml(cleanedContentFix);
                            var allTextFix = tempDocFix.DocumentNode.InnerHtml;
                            var lastQuestionIndexFix = allTextFix.LastIndexOf("?");

                            if (lastQuestionIndexFix > 0)
                            {
                                var questionStartersFix = new[] { "<p", "<span", "<div" };
                                var bestStartIndexFix = 0;

                                foreach (var starter in questionStartersFix)
                                {
                                    var starterIndexFix = allTextFix.LastIndexOf(starter, lastQuestionIndexFix, StringComparison.OrdinalIgnoreCase);
                                    if (starterIndexFix >= 0 && starterIndexFix > bestStartIndexFix)
                                    {
                                        bestStartIndexFix = starterIndexFix;
                                    }
                                }

                                savedQuestionText = allTextFix.Substring(bestStartIndexFix, lastQuestionIndexFix - bestStartIndexFix + 1);
                            }
                        }
                    }
                    else
                    {
                        savedQuestionText = cleanedContentFix.Trim();
                    }
                }

                // Additional fallback for 10932
                if (string.IsNullOrEmpty(savedQuestionText) || savedQuestionText.Length < 50)
                {
                    var rawHtmlFix = testSpanForFix?.InnerHtml ?? content;
                    var completeQuestionPatternFix = @"<p[^>]*>(?:(?!</p>).)*?\?.*?</p>";
                    var completeMatchFix = Regex.Match(rawHtmlFix, completeQuestionPatternFix, RegexOptions.Singleline | RegexOptions.IgnoreCase);

                    if (completeMatchFix.Success)
                    {
                        savedQuestionText = completeMatchFix.Value;
                        savedQuestionText = Regex.Replace(savedQuestionText, @"<p[^>]*class=['""]float-left[^>]*>.*?</p>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                    }
                }

                // Original alignment fix continues below...
                string questionSpanId = $"unique-span-15-{_moduleStr}";
                string standardsBoxId = $"unique-div-6-{_moduleStr}";

                // Find the question span
                int spanStartPos = modifiedContentTemp.IndexOf($"<span id='{questionSpanId}'>");
                if (spanStartPos >= 0)
                {
                    // Find the end of the question text (where it says "and the districts requirements for health education?")
                    int questionEndPos = modifiedContentTemp.IndexOf("and the districts requirements for health education?", spanStartPos);
                    if (questionEndPos >= 0)
                    {
                        // Find the span close that comes after the question text
                        int spanCloseAfterQuestion = modifiedContentTemp.IndexOf("</span>", questionEndPos);

                        // Find the standards box
                        int standardsPos = modifiedContentTemp.IndexOf($"<div id=\"{standardsBoxId}\">", spanCloseAfterQuestion);

                        if (spanCloseAfterQuestion > 0 && standardsPos > spanCloseAfterQuestion)
                        {
                            // Find the end of the standards div
                            int standardsEndPos = modifiedContentTemp.IndexOf("</div>", standardsPos);
                            if (standardsEndPos > standardsPos)
                            {
                                standardsEndPos += 6; // Include the "</div>"
                                                      // Extract the standards box
                                string standardsContent = modifiedContentTemp.Substring(standardsPos, standardsEndPos - standardsPos);
                                // Remove it from current position
                                modifiedContentTemp = modifiedContentTemp.Remove(standardsPos, standardsEndPos - standardsPos);
                                // Insert it before the span close (after the question text)
                                modifiedContentTemp = modifiedContentTemp.Insert(spanCloseAfterQuestion, standardsContent);

                                return modifiedContentTemp;
                            }
                        }
                    }
                }
            }
            // ****END CRITICAL TEMP FIX FOR QUESTION Modules/Questions/60217/2/10932 MISALIGNMENT, 7/9/2025*****
        
            // Generate the modified HTML
            string modifiedContent = doc.DocumentNode.OuterHtml;
            Console.WriteLine("content modified string: ", modifiedContent);

            return modifiedContent;
        }

        private string WrapInModal(string content, string modalId, string questionStr, string firstQuestionMarkNode)
        {
            return $@"
                <div class=""modal fade"" id=""{modalId}"" tabindex=""-1"" aria-labelledby=""noteModalLabel"" aria-hidden=""true"">
                    <div class=""modal-dialog"" role=""document"">
                        <div class=""modal-content"">
                            <div class=""bt-5 bt-primary modal-header"">
                                <h5 class=""modal-title"" id=""noteModalLabel""><span class=""cdc-icon-info-circle-light mr-2 x24""></span>{questionStr}</h5>
                            </div>
                            <div class=""modal-body font-weight-normal overflow-auto"">
                                {questionPage.QuestionDispOrder}{firstQuestionMarkNode}</br></br>
                                {content}
                            </div>
                            <div class=""modal-footer"">
                                <button type=""button"" class=""btn btn-primary"" data-bs-dismiss=""modal"">Close</button>
                            </div>
                        </div>
                    </div>
                </div>";
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            //await sessionStorage.SetItemAsync("QuestionId", QestionId);
            await JSRuntime.InvokeVoidAsync("blazorExtensions.initializeTooltip", ".cdc-icon-question-circle-light");

            // due to bad html formatted data, we are using UI to move the modal icon 
            await JSRuntime.InvokeVoidAsync("moveIcons", ".questionWrapper");

            // Call the function to add margin if elements are too close, change numeric value if you need more spacing
            await JSRuntime.InvokeVoidAsync("addMarginIfClose", 25);
        }
        protected override void OnInitialized()
        {
            // Origin - https://localhost/ShiPublic/Modules/Questions.aspx

            // API -  not ready yet, most likly should be redone as we have in WPAT...

        }

        protected override async Task OnInitializedAsync()
        {
            await JSRuntime.InvokeVoidAsync("initMetrics", title);
            try
            {
                teamId = GetTeamId();
                //// TeamIndexID comes for parameters
                ICollection<TeamIndex> teamIndices = await httpClient.GetTeamIndexByTeamID(teamId);
                TeamIndex tI = teamIndices.Where(s => s.TeamIndexId == TeamIndexID).FirstOrDefault();
                if (tI == null)
                {
                    // Redirect to access denied
                    navManager.NavigateTo("api/noaccesslogout", true);

                }
            }
            catch (ApiException ex)
            {

                if (ex.StatusCode == 404)
                {
                    navManager.NavigateTo("api/noaccesslogout", true);
                    // ignore
                }
            }



            await sessionStorage.SetItemAsync("QuestionId", QestionId);
            var isOldShiValue = await sessionStorage.GetItemAsStringAsync("OldShi");


            if (isOldShiValue == "true")
            {
                string currentUri = navManager.Uri;

                if (currentUri.Contains("/Modules/Questions/"))
                {
                    navManager.NavigateTo($"/default/SHIHome"); //redirect
                }
            }

            await base.OnInitializedAsync();
            //await LoadData();
        }
        protected override async Task OnParametersSetAsync()
        {

            await LoadData();
            //await base.OnParametersSetAsync();
            isUpdatingQuestion = false;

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

        protected async Task invokeInterationMetrics()
        {
            //custom metrics interaction invoke SHI | click-resources | {location, Q#}
            string customMetricString = $" SHI | click-resources | Mod{ModuleID}";
            await JSRuntime.InvokeVoidAsync("customMetricInit", "DASH SHI", "o", customMetricString);
        }
    }
}
