using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SHI.UI.Data;
using SHI.UI.Services.Base;
//using HeaderFooter = SHI.UI.Services.Base.HeaderFooter;

namespace SHI.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToExcelController : ControllerBase
    {
        private IClient _httpClient;
        public ToExcelController(IClient httpClient)
        {
            _httpClient = httpClient;
        }


        /// <summary>
        /// To use with PApps Admin
        /// /api/ToExcel/GetUsersList
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetUsersList")]
        public async Task<FileContentResult> GetUsersList()
        {
            List<AdminUserData>? adminUsers = null;
            try
            {
                XLWorkbook wb = new XLWorkbook();
                IXLWorksheet ws;
                string wsDSName = "All User Emails";
                wb.Worksheets.Add(wsDSName);
                ws = wb.Worksheets.Worksheet(wsDSName);

                adminUsers = (List<AdminUserData>?)await _httpClient.AdminUserDatasAsync();

                if (adminUsers != null && adminUsers.Any())
                {
                    // Headers:
                    ws.Cell("B1").Value = "SHI Team Name";
                    ws.Cell("C1").Value = "Email";
                    ws.Cell("D1").Value = "Assessment Type";
                    ws.Cell("E1").Value = "State";
                    var headerRange = ws.Range("B1:E1");
                    headerRange.Style.Fill.BackgroundColor = XLColor.Green;
                    headerRange.Style.Font.FontColor = XLColor.White;
                    headerRange.Style.Font.Bold = true;

                    ws.Cell("A2").InsertData(adminUsers);
                    ws.Columns().AdjustToContents();
                }

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);


                    return this.File(
                   fileContents: stream.ToArray(),
                   contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                   fileDownloadName: "All User Emails" + "__" + DateTime.Now.ToString("MMM_dd_yyyy") + ".xlsx");
                }


            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// {A}/{B} are temporarly fis for simplify routing, can be done better, but still valid
        /// </summary>
        /// <param name="IndexID"></param>
        /// <returns></returns>
        [HttpGet("{IndexID}/{A}/{B}")]
        public async Task<FileContentResult> GetExcelOverall(int IndexID)
        {
            SHIHeader SHIHeader;
            string shiName = string.Empty;
            string strEditionData = string.Empty;
            string shiCreatedOn = string.Empty;
            string shiLastActivity = string.Empty;
            int editionId;
            string LongSHIData = string.Empty;

            try
            {
                int intIndexID = IndexID;
                XLWorkbook wb = new XLWorkbook();
                IXLWorksheet ws;
                string wsDSName = "Overall  Scorecard";
                wb.Worksheets.Add(wsDSName);
                ws = wb.Worksheets.Worksheet(wsDSName);
                int intNewRow = 0;
                //Data
                List<OverallScorecard>? overallScorecards = null;
                List<OverallScorecardViewData> viewModel;
                // First rows data
                SHIHeader = await _httpClient.SHIHeadersAsync(intIndexID);
                if (SHIHeader != null)
                {
                    shiName = SHIHeader.IndexName;
                    shiCreatedOn = SHIHeader.CreatedDt.ToString("MM/dd/yyyy");
                    shiLastActivity = SHIHeader.LastLoggedIn.ToString("MM/dd/yyyy");
                    editionId = SHIHeader.EditionId;
                    VwEdition editionData = await _httpClient.VwEditionsGETAsync(editionId);
                    if (editionData != null)
                    {
                        strEditionData = editionData.Title;

                    }
                }
                LongSHIData = "SHI Name:  " + shiName + "  SHI Edtion:  " + strEditionData + "  Created:  " + shiCreatedOn + "  Last Activity:  " + shiLastActivity;

                overallScorecards = (List<OverallScorecard>?)await _httpClient.OverallScorecardsAsync(intIndexID).ConfigureAwait(false);

                if (overallScorecards != null && overallScorecards.Any())
                {
                    viewModel = new List<OverallScorecardViewData>();

                    foreach (OverallScorecard ovSC in overallScorecards)
                    {
                        OverallScorecardViewData item = new OverallScorecardViewData
                        {
                            ModuleId = (byte)ovSC.ModuleId,
                            ModuleAbbr = ovSC.ModuleAbbr,
                            Module = "Module " + ovSC.ModuleId.ToString() + " - " + ovSC.Module,
                            Score = ovSC.Score,
                            Status = ovSC.Status.Trim(),

                        };
                        viewModel.Add(item);
                    }
                    // Headers:
                    // now shift down:
                    ws.Range("A1:G1").Merge();
                    ws.Cell("A1").Value = "Overall Scorecard ";  // Bold
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 16;
                    ws.Range("A2:G2").Merge();   // All editon data
                    ws.Cell("A2").Value = LongSHIData;  // All editon data
                    ws.Range("A3:A4").Merge();
                    ws.Cell("A3").Value = "Modules";
                    ws.Range("B3:B4").Merge();
                    ws.Cell("B3").Value = "Discussion Question Status";
                    ws.Cell("B3").Style.Alignment.WrapText = true;
                    ws.Range("A3:B4").Style.Fill.BackgroundColor = XLColor.LightGray;
                    ws.Range("C3:D3").Merge();
                    ws.Cell("C3").Value = "Low";
                    ws.Range("C3:D4").Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                    //Color Red
                    ws.Range("E3:F3").Merge();
                    ws.Cell("E3").Value = "Medium";
                    ws.Range("E3:F4").Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                    //Color  yellow
                    ws.Cell("G3").Value = "High";
                    ws.Range("G3:G4").Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);    // ' rgb(155, 187, 89) green
                    //Color green
                    // Second header
                    ws.Cell("C4").Value = "0-20%";
                    ws.Cell("D4").Value = "21-40%";
                    ws.Cell("E4").Value = "41-60%";
                    ws.Cell("F4").Value = "61-80%";
                    ws.Cell("G4").Value = "81-100%";
                    // Bold for headers:
                    ws.Range("A3:G4").Style.Font.Bold = true;
                    //Alignment
                    ws.Range("A3:G4").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    ws.Range("A3:G4").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);


                    //Data:
                    if (viewModel.Any())
                    {
                        intNewRow = ws.RowsUsed().Count();

                        for (int i = 0; i <= viewModel.Count - 1; i++)
                        {
                            int j = intNewRow + i;
                            ws.Cell("A" + (j + 1).ToString()).Value = viewModel[i].Module.ToString();
                            ws.Cell("B" + (j + 1).ToString()).Value = viewModel[i].Status.ToString();
                            // Bold for status in Progress
                            if (viewModel[i].Status.ToString().Trim() == "In Progress")
                            {
                                ws.Cell("B" + (j + 1).ToString()).Style.Font.Bold = true;
                            }
                            //Values:
                            if (viewModel[i].col0_20 != null)
                            {
                                ws.Cell("C" + (j + 1).ToString()).Value = "✓";
                            }
                            if (viewModel[i].col21_40 != null)
                            {
                                ws.Cell("D" + (j + 1).ToString()).Value = "✓";
                            }
                            if (viewModel[i].col41_60 != null)
                            {
                                ws.Cell("E" + (j + 1).ToString()).Value = "✓";
                            }
                            if (viewModel[i].col61_80 != null)
                            {
                                ws.Cell("F" + (j + 1).ToString()).Value = "✓";
                            }
                            if (viewModel[i].col81_100 != null)
                            {
                                ws.Cell("F" + (j + 1).ToString()).Value = "✓";
                            }
                            //Colors:
                            if (j % 2 == 0)
                            {
                                //Lighter
                                ws.Range("C" + (j + 1).ToString() + ":" + "D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(235, 201, 199); // 'Light red
                                ws.Range("E" + (j + 1).ToString() + ":" + "F" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 249, 219); // 'light yellow
                                ws.Cell("G" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 234, 205); // 'light green

                            }
                            else
                            {
                                //Lightest
                                ws.Range("C" + (j + 1).ToString() + ":" + "D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 237, 236);
                                ws.Range("E" + (j + 1).ToString() + ":" + "F" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 253, 245);
                                ws.Cell("G" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(246, 249, 241);

                            }

                        }
                        ws.Column(1).Width = 60;
                        ws.Column(2).Width = 20;
                        // Lines:
                        //int intRowUsed = ws.RowsUsed().Count();
                        //ws.Range("A1:G" + intRowUsed.ToString()).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    }

                }
                else
                {
                    ws.Range("A" + intNewRow + ":" + "G" + intNewRow).Merge();
                    ws.Cell("A" + intNewRow.ToString()).Value = "No Data";
                    ws.Cell("A" + intNewRow.ToString()).Style.Font.Bold = true;
                }






                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);


                    return this.File(
                   fileContents: stream.ToArray(),
                   contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                   fileDownloadName: "Overall Scorecard" + "__" + DateTime.Now.ToString("MMM_dd_yyyy") + ".xlsx");
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        [HttpGet("{TeamIndexId}/{ModuleID}")]
        public async Task<FileContentResult> GetReportExcelSingle(int TeamIndexId, int ModuleID)
        {
            try
            {
                // Get single headers   api/HeaderFooter/46260/1
                List<HeaderAndFooter> lstHeadersForModule = (List<HeaderAndFooter>)await _httpClient.HeaderFooterAsync(TeamIndexId, ModuleID).ConfigureAwait(false);
                // body for the workshit
                List<ScorecardReportModule> scorecardReports = await GetScorecardReportModules(TeamIndexId, ModuleID);

                int intModule = ModuleID;
                XLWorkbook wb = new XLWorkbook();
                IXLWorksheet ws;
                string wsDSName = "Mod " + intModule + " Summary Of Questions";

                wb.Worksheets.Add(wsDSName);
                ws = wb.Worksheets.Worksheet(wsDSName);
                int intNewRow = 0;
                if (lstHeadersForModule != null && lstHeadersForModule.Any())
                {



                    ws.Range("A1:G1").Merge();
                    ws.Range("A1:G1").Style.Alignment.WrapText = true;

                    ws.Cell("A1").Value = lstHeadersForModule[0].Header;
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 18;
                    ws.Cell("A1").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                    ws.Rows(1, 1).AdjustToContents();
                    var curRow = ws.Rows(1, 1);
                    curRow.Height = 20;

                    ws.Range("A2:G2").Merge();
                    ws.Range("A2:G2").Style.Alignment.WrapText = true;
                    ws.Cell("A2").Value = lstHeadersForModule[1].Header;
                    ws.Cell("A2").Style.Font.Bold = true;
                    ws.Cell("A2").Style.Font.FontSize = 14;
                    ws.Rows(2, 2).AdjustToContents();
                    curRow = ws.Rows(2, 2);
                    curRow.Height = 20;

                    ws.Range("A3:G3").Merge();
                    ws.Range("A3:G3").Style.Alignment.WrapText = true;
                    ws.Cell("A3").Value = lstHeadersForModule[2].Header;
                    ws.Cell("A3").Style.Font.FontSize = 12;

                    int intRowsCount = ws.RowsUsed().Count();
                    intNewRow = intRowsCount + 1;

                    // 1st Row only:
                    ws.Cell("A" + intNewRow.ToString()).Value = "#";
                    ws.Cell("A" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("A" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;


                    ws.Cell("B" + intNewRow.ToString()).Value = "Criteria";
                    ws.Cell("B" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("B" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                    ws.Cell("C" + intNewRow.ToString()).Value = "Fully in Place";
                    ws.Cell("C" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("C" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);    // ' rgb(155, 187, 89) green

                    ws.Cell("D" + intNewRow.ToString()).Value = "Partially in Place";
                    ws.Cell("D" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("D" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);   // ' yellow  rgb(255, 222, 64)

                    ws.Cell("E" + intNewRow.ToString()).Value = "Under Development";
                    ws.Cell("E" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("E" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);      // ' Red rgb(192, 80, 77)

                    ws.Cell("F" + intNewRow.ToString()).Value = "Not in Place";
                    ws.Cell("F" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("F" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                    ws.Cell("G" + intNewRow.ToString()).Value = "Does not Apply";
                    ws.Cell("G" + intNewRow.ToString()).Style.Font.Bold = true;
                    ws.Cell("G" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                    ws.Column(1).Width = 10;
                    ws.Column(2).Width = 120;
                    ws.Column(3).Width = 20;
                    ws.Column(4).Width = 20;
                    ws.Column(5).Width = 20;
                    ws.Column(6).Width = 30;
                    ws.Column(7).Width = 30;


                    // Data
                    intNewRow = ws.RowsUsed().Count();
                    for (int i = 0; i <= scorecardReports.Count - 1; i++)
                    {
                        int j = intNewRow + i;

                        //Test image
                        //var imagePath = "wwwroot/images/" + 1 + ".png";
                        //var image = ws.AddPicture(imagePath).MoveTo(ws.Cell("B" + (j + 1).ToString()));

                        ws.Cell("A" + (j + 1).ToString()).Value = scorecardReports[i].QuestionNumber.ToString();
                        ws.Cell("B" + (j + 1).ToString()).Value = scorecardReports[i].Criteria.ToString();
                        ws.Cell("B" + (j + 1).ToString()).Style.Alignment.WrapText = true;

                        ws.Cell("C" + (j + 1).ToString()).Value = scorecardReports[i].FullyInPlace.ToString();
                        ws.Cell("D" + (j + 1).ToString()).Value = scorecardReports[i].PartiallyInPlace.ToString();
                        ws.Cell("E" + (j + 1).ToString()).Value = scorecardReports[i].UnderDevelopment.ToString();

                        if (j % 2 == 0)
                        {
                            ws.Cell("C" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 234, 205); // 'light green
                            ws.Cell("D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 249, 219); // 'light yellow
                            ws.Cell("E" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(235, 201, 199); // 'Light red
                        }
                        else
                        {
                            ws.Cell("C" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(246, 249, 241); // 
                            ws.Cell("D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 253, 245); // 
                            ws.Cell("E" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 237, 236); // 
                        }

                        ws.Cell("F" + (j + 1).ToString()).Value = scorecardReports[i].NotInPlace.ToString();
                        if (scorecardReports[i].DoesNotApply != null)
                        {
                            ws.Cell("G" + (j + 1).ToString()).Value = scorecardReports[i].DoesNotApply.ToString();
                        }


                    }
                    int intLastRow = ws.RowsUsed().Count();
                    ws.Cell("B" + intLastRow).Style.Font.Bold = true;
                    ws.Range("A" + intLastRow + ":" + "G" + intLastRow).Style.Fill.BackgroundColor = XLColor.LightBlue;
                    // use lstHeadersForModule[3].Header - Total
                    //      lstHeadersForModule[4].Header - score
                    // Total and score:
                    intNewRow = ws.RowsUsed().Count() + 2;
                    ws.Cell("F" + intNewRow).Value = lstHeadersForModule[3].Header.ToString();
                    ws.Cell("F" + intNewRow).Style.Font.Bold = true;
                    //ws.Cell("G" + intNewRow).DataType = XLDataType.Text;

                    ws.Cell("G" + intNewRow).Value = lstHeadersForModule[3].Value.ToString();
                    //ws.Cell("G" + intNewRow).SetValue<string>(lstHeadersForModule[4].Header);

                    ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);    // ' rgb(155, 187, 89) green

                    intNewRow = intNewRow + 1;
                    ws.Cell("F" + intNewRow).Value = lstHeadersForModule[4].Header.ToString();
                    ws.Cell("F" + intNewRow).Style.Font.Bold = true;
                    ws.Cell("G" + intNewRow).Value = lstHeadersForModule[4].Value.ToString();



                    string stringData = lstHeadersForModule[4].Value.ToString();
                    string strNumber = stringData.Remove(stringData.IndexOf("%"));

                    int num;
                    bool int_OK;
                    int_OK = int.TryParse(strNumber, out num);
                    if (int_OK == true)
                    {
                        if (num >= 81 & num <= 100)
                        {
                            ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);
                            ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);
                        }
                        if (num >= 41 & num <= 80)
                        {
                            ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                            ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                        }
                        if (num >= 0 & num <= 40)
                        {
                            ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                            ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                        }
                    }

                }
                else
                {


                    ws.Range("A" + intNewRow + ":" + "G" + intNewRow).Merge();
                    ws.Cell("A" + intNewRow.ToString()).Value = "No Data";
                    ws.Cell("A" + intNewRow.ToString()).Style.Font.Bold = true;



                }

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);


                    return this.File(
                   fileContents: stream.ToArray(),
                   contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                   fileDownloadName: "Module " + ModuleID.ToString() + " Scorecard_and_PlanningQuestions" + "__" + DateTime.Now.ToString("MMM_dd_yyyy") + ".xlsx");
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet("{TeamIndexId}")]
        public async Task<FileContentResult> GetReportExcelALL(int TeamIndexId)
        {
            try
            {

                // Get modules api/LkuModules to list of int
                List<int> lstModulesIds = await GetMofulesIds();
                // Get all headers   api/HeaderFooter/46260/0
                List<HeaderAndFooter> lstHeaders = await GetAllHeaders(TeamIndexId);

                List<HeaderAndFooter> lstHeadersForModule;
                XLWorkbook wb = new XLWorkbook();
                string myName = "ScoreCardReport";


                if (lstModulesIds != null && lstModulesIds.Any())
                {
                    foreach (int moduleId in lstModulesIds)
                    {
                        lstHeadersForModule = lstHeaders.Where(x => x.ModuleId == moduleId).ToList();
                        // body for the workshit  // Get body api/ScorecardReportModules/46260/1
                        //List<ScorecardReportModule> scorecardReports = (List<ScorecardReportModule>)await _httpClient.ScorecardReportModulesAsync(TeamIndexId, moduleId).ConfigureAwait(false);
                        List<ScorecardReportModule> scorecardReports = await GetScorecardReportModules(TeamIndexId, moduleId);
                        // we get all the data. let's build th File:
                        int intModule = moduleId;
                        IXLWorksheet ws;
                        string wsDSName = "Mod " + intModule + " Summary Of Questions";
                        wb.Worksheets.Add(wsDSName);
                        ws = wb.Worksheets.Worksheet(wsDSName);
                        int intNewRow = 0;  // Alex - control that value !!!!
                        if (lstHeadersForModule != null && lstHeadersForModule.Any())
                        {
                            //Top 3 rowa. ,like Module 1: School Health and Safety Policies and Environment
                            //                  Scorecard for Questions Completed in Module 1 and edition
                            ws.Range("A1:G1").Merge();
                            ws.Range("A1:G1").Style.Alignment.WrapText = true;

                            ws.Cell("A1").Value = lstHeadersForModule[0].Header;
                            ws.Cell("A1").Style.Font.Bold = true;
                            ws.Cell("A1").Style.Font.FontSize = 18;
                            ws.Cell("A1").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                            ws.Rows(1, 1).AdjustToContents();
                            var curRow = ws.Rows(1, 1);
                            curRow.Height = 20;

                            ws.Range("A2:G2").Merge();
                            ws.Range("A2:G2").Style.Alignment.WrapText = true;
                            ws.Cell("A2").Value = lstHeadersForModule[1].Header;
                            ws.Cell("A2").Style.Font.Bold = true;
                            ws.Cell("A2").Style.Font.FontSize = 14;
                            ws.Rows(2, 2).AdjustToContents();
                            curRow = ws.Rows(2, 2);
                            curRow.Height = 20;

                            ws.Range("A3:G3").Merge();
                            ws.Range("A3:G3").Style.Alignment.WrapText = true;
                            ws.Cell("A3").Value = lstHeadersForModule[2].Header;
                            ws.Cell("A3").Style.Font.FontSize = 12;

                        }
                        int intRowsCount = ws.RowsUsed().Count();
                        intNewRow = intRowsCount + 1;

                        if (scorecardReports != null && scorecardReports.Any())
                        {
                            // 1st Row only:
                            ws.Cell("A" + intNewRow.ToString()).Value = "#";
                            ws.Cell("A" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("A" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;


                            ws.Cell("B" + intNewRow.ToString()).Value = "Criteria";
                            ws.Cell("B" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("B" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                            ws.Cell("C" + intNewRow.ToString()).Value = "Fully in Place";
                            ws.Cell("C" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("C" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);    // ' rgb(155, 187, 89) green

                            ws.Cell("D" + intNewRow.ToString()).Value = "Partially in Place";
                            ws.Cell("D" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("D" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);   // ' yellow  rgb(255, 222, 64)

                            ws.Cell("E" + intNewRow.ToString()).Value = "Under Development";
                            ws.Cell("E" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("E" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);      // ' Red rgb(192, 80, 77)

                            ws.Cell("F" + intNewRow.ToString()).Value = "Not in Place";
                            ws.Cell("F" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("F" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                            ws.Cell("G" + intNewRow.ToString()).Value = "Does not Apply";
                            ws.Cell("G" + intNewRow.ToString()).Style.Font.Bold = true;
                            ws.Cell("G" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.LightBlue;

                            ws.Column(1).Width = 10;
                            ws.Column(2).Width = 120;
                            ws.Column(3).Width = 20;
                            ws.Column(4).Width = 20;
                            ws.Column(5).Width = 20;
                            ws.Column(6).Width = 30;
                            ws.Column(7).Width = 30;


                            // Data
                            intNewRow = ws.RowsUsed().Count();
                            for (int i = 0; i <= scorecardReports.Count - 1; i++)
                            {
                                int j = intNewRow + i;
                                ws.Cell("A" + (j + 1).ToString()).Value = scorecardReports[i].QuestionNumber.ToString();
                                ws.Cell("B" + (j + 1).ToString()).Value = scorecardReports[i].Criteria.ToString();
                                ws.Cell("B" + (j + 1).ToString()).Style.Alignment.WrapText = true;

                                ws.Cell("C" + (j + 1).ToString()).Value = scorecardReports[i].FullyInPlace.ToString();
                                ws.Cell("D" + (j + 1).ToString()).Value = scorecardReports[i].PartiallyInPlace.ToString();
                                ws.Cell("E" + (j + 1).ToString()).Value = scorecardReports[i].UnderDevelopment.ToString();

                                if (j % 2 == 0)
                                {
                                    ws.Cell("C" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 234, 205); // 'light green
                                    ws.Cell("D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 249, 219); // 'light yellow
                                    ws.Cell("E" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(235, 201, 199); // 'Light red
                                }
                                else
                                {
                                    ws.Cell("C" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(246, 249, 241); // 
                                    ws.Cell("D" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 253, 245); // 
                                    ws.Cell("E" + (j + 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(248, 237, 236); // 
                                }

                                ws.Cell("F" + (j + 1).ToString()).Value = scorecardReports[i].NotInPlace.ToString();
                                if (scorecardReports[i].DoesNotApply != null)
                                {
                                    ws.Cell("G" + (j + 1).ToString()).Value = scorecardReports[i].DoesNotApply.ToString();
                                }



                            }
                            int intLastRow = ws.RowsUsed().Count();
                            ws.Cell("B" + intLastRow).Style.Font.Bold = true;
                            ws.Range("A" + intLastRow + ":" + "G" + intLastRow).Style.Fill.BackgroundColor = XLColor.LightBlue;
                            // use lstHeadersForModule[3].Header - Total
                            //      lstHeadersForModule[4].Header - score
                            // Total and score:
                            intNewRow = ws.RowsUsed().Count() + 2;
                            ws.Cell("F" + intNewRow).Value = lstHeadersForModule[3].Header.ToString();
                            ws.Cell("F" + intNewRow).Style.Font.Bold = true;
                            //ws.Cell("G" + intNewRow).DataType = XLDataType.Text;

                            ws.Cell("G" + intNewRow).Value = lstHeadersForModule[3].Value.ToString();
                            //ws.Cell("G" + intNewRow).SetValue<string>(lstHeadersForModule[4].Header);

                            ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);    // ' rgb(155, 187, 89) green

                            intNewRow = intNewRow + 1;
                            ws.Cell("F" + intNewRow).Value = lstHeadersForModule[4].Header.ToString();
                            ws.Cell("F" + intNewRow).Style.Font.Bold = true;
                            ws.Cell("G" + intNewRow).Value = lstHeadersForModule[4].Value.ToString();


                            string stringData = lstHeadersForModule[4].Value.ToString();
                            string strNumber = stringData.Remove(stringData.IndexOf("%"));

                            int num;
                            bool int_OK;
                            int_OK = int.TryParse(strNumber, out num);
                            if (int_OK == true)
                            {
                                if (num >= 81 & num <= 100)
                                {
                                    ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);
                                    ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);
                                }
                                if (num >= 41 & num <= 80)
                                {
                                    ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                                    ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                                }
                                if (num >= 0 & num <= 40)
                                {
                                    ws.Cell("G" + (intNewRow - 1).ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                                    ws.Cell("G" + intNewRow).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                                }
                            }

                            //Last 2 rows legend:
                            intNewRow = intNewRow + 1;

                            ws.Range("D" + intNewRow + ":" + "E" + intNewRow).Merge();
                            ws.Cell("D" + intNewRow.ToString()).Value = "Score Legend";

                            ws.Cell("D" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);


                            intNewRow = intNewRow + 1;

                            ws.Cell("D" + intNewRow.ToString()).Value = "81 - 100%";
                            ws.Cell("D" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("D" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);
                            ws.Cell("E" + intNewRow.ToString()).Value = "High";
                            ws.Cell("E" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("E" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(155, 187, 89);

                            intNewRow = intNewRow + 1;
                            ws.Cell("D" + intNewRow.ToString()).Value = "41 - 80%";
                            ws.Cell("D" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("D" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);
                            ws.Cell("E" + intNewRow.ToString()).Value = "Medium";
                            ws.Cell("E" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("E" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 222, 64);

                            intNewRow = intNewRow + 1;
                            ws.Cell("D" + intNewRow.ToString()).Value = "0 - 40%";
                            ws.Cell("D" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("D" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);
                            ws.Cell("E" + intNewRow.ToString()).Value = "Low";
                            ws.Cell("E" + intNewRow.ToString()).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            ws.Cell("E" + intNewRow.ToString()).Style.Fill.BackgroundColor = XLColor.FromArgb(192, 80, 77);

                        }
                        else
                        {
                            ws.Range("A" + intNewRow + ":" + "G" + intNewRow).Merge();
                            ws.Cell("A" + intNewRow.ToString()).Value = "No Data";
                            ws.Cell("A" + intNewRow.ToString()).Style.Font.Bold = true;
                        }

                    }

                }

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);


                    return this.File(
                   fileContents: stream.ToArray(),
                   contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                   fileDownloadName: "AllModules_Scorecard_Summary" + "__" + DateTime.Now.ToString("MMM_dd_yyyy") + ".xlsx"
                                                );
                }


                // Use SHi OLD approach to build na Excel file

            }
            catch (Exception)
            {

                throw;
            }

        }

        protected async Task<List<ScorecardReportModule>> GetScorecardReportModules(int TeamIndexId, int ModuleID)
        {
            List<ScorecardReportModule>? scorecardReportModules = null;
            try
            {
                scorecardReportModules = (List<ScorecardReportModule>?)await _httpClient.ScorecardReportModulesAsync(TeamIndexId, ModuleID).ConfigureAwait(false);
                if (scorecardReportModules != null && scorecardReportModules.Any())
                {

                }
                else
                {
                    scorecardReportModules = new List<ScorecardReportModule>();

                }
                return scorecardReportModules;

            }


            catch (ApiException ex)
            {
                if (ex.StatusCode == 200)
                {
                    return scorecardReportModules;
                }
                else
                {
                    throw;
                }

            }
        }
        protected async Task<List<HeaderAndFooter>> GetAllHeaders(int TeamIndexId)
        {
            List<HeaderAndFooter>? headersFooters = null;
            try
            {


                headersFooters = (List<HeaderAndFooter>)await _httpClient.HeaderFooterAsync(TeamIndexId, 0).ConfigureAwait(false);
                if (headersFooters != null && headersFooters.Any())
                {
                    // we are ok
                }
                else
                {
                    headersFooters = new List<HeaderAndFooter>();
                }

            }
            catch (Exception)
            {

                throw;
            }
            return headersFooters;





        }
        protected async Task<List<int>> GetMofulesIds()
        {
            List<int> lstIds = new List<int>();

            ICollection<LkuModule> modules = await _httpClient.LkuModulesAllAsync().ConfigureAwait(false);

            if (modules != null && modules.Any())
            {
                lstIds = modules.Select(c => c.ModuleId).ToList();

            }
            return lstIds;
        }
    }


}
