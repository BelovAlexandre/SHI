using SHI.UI.Data;
using SHI.UI.Services.Base;
using System.Net.Mail;
using System.Text;

namespace SHI.UI.Helper
{
    /// <summary>
    /// See TeamSecurity in PECAT
    /// </summary>
    public class EmailHelper
    {


        IClient httpClient;
        readonly IConfiguration Configuration;
        ConfigValue configValue = null;


        public EmailHelper(IConfiguration iConfiguration, IClient _httpClient)
        {
            Configuration = iConfiguration;
            configValue = new ConfigValue(Configuration);
            httpClient = _httpClient;

        }
        public enum enuEmailType
        {
            /// <summary>
            /// EmailID wil be enuEmailType.NewTeam + 1
            /// </summary>
            NewTeam,
            EditTeamInfo,
            DeletedTeamInfo,
            ResetReferenceNumber,
            ForgotReferenceNumber,
            JoinExistingTeam,
            EmailReferenceNumber
        }

        public async void SendSatisfactionEmail(int selectedID, string strFeedBack)
        {
            string radioHtml = string.Empty;
            if (string.IsNullOrEmpty(strFeedBack))
            {
                strFeedBack = "No response";
            }
            // Get lookup
            List<LkuSatisfactionStatus>? lstSatisfactions = (await httpClient.LkuSatisfactionStatusAsync())
                .Where(item => item.SatisfactionStatusId > 0)
                .ToList();
            if (lstSatisfactions == null || !lstSatisfactions.Any())
                return;

            // styles
            const string fontStyle = "font-family: Arial, sans-serif; color: #666; font-size: 14px;";
            const string radioButtonStyle = "font-size: 18px; line-height: 18px; width: 18px; display: inline-block; vertical-align: middle;";
            const string filledCircle = "&#9679;";
            const string emptyCircle = "&#9675;";

            // html body
            StringBuilder bodyHtml = new StringBuilder();
            bodyHtml.AppendFormat("<div style=\"{0}\">\n", fontStyle);
            bodyHtml.Append("<h2 style=\"font-weight: normal; font-size: 16px; margin-bottom: 15px;\">How satisfied are you with the School Health Index (SHI) application?</h2>\n");

            // Radio buttons for satisfaction rating
            foreach (var item in lstSatisfactions)
            {
                string bulletSymbol = string.Format("<span style=\"{0}\">{1}</span> ",
                    radioButtonStyle,
                    item.SatisfactionStatusId == selectedID ? filledCircle : emptyCircle);

                bodyHtml.AppendFormat("<div style=\"margin-bottom: 10px;\">{0}{1}</div>\n",
                    bulletSymbol,
                    item.SatisfactionStatus);
            }

            // Feedback section
            bodyHtml.Append("\n<div style=\"margin-top: 15px;\">\n");
            bodyHtml.Append("    <div style=\"font-weight: bold;\">Feedback:</div>\n");
            bodyHtml.AppendFormat("    <div style=\"margin-top: 5px; padding: 8px;\">{0}</div>\n", strFeedBack);
            bodyHtml.Append("</div>\n</div>");

            // Send the email

            SendMailMessage(configValue.EmailSender(), configValue.SurveyEmailReceiver(), "", "", "SHI Satisfaction Survey Response", bodyHtml.ToString());
        }


        public async void SendContactUsEmail(ContactUsModel contactUsModel)
        {
            string OrgType = string.Empty;
            string emailSubject = string.Empty;
            string emailBody = string.Empty;
            //Get all the values:
            if (contactUsModel != null)
            {
                OrgType = contactUsModel.OrganizationTypeName;
                //emailSubject = contactUsModel.SubjectName;
            }
            else
            {
                OrgType = "N/A";
                //emailSubject = "N/A";
            }


            StringBuilder sb = new StringBuilder();
            sb.Append("<p>DASH SHI Support,</p>");
            sb.Append("<div>");
            sb.Append("<p>");
            sb.Append("My name is ");
            sb.Append(contactUsModel.Name);
            sb.Append(" and I'm a ");
            sb.Append(contactUsModel.OrganizationTypeName);
            sb.Append(" affiliate ");
            sb.Append("I'm writing this to you from the DPH School Health Index (SHI) &quot;Contact Us&quot; page.");
            sb.Append("</p>");
            sb.Append("<ul>");
            sb.Append("<li>");
            sb.Append("My comment is on the subject of ");
            sb.Append(contactUsModel.SubjectName);
            sb.Append("</li>");
            sb.Append("<li>");
            sb.Append("Please reply to me via Email at ");
            sb.Append("<a href='mailto:");
            sb.Append(contactUsModel.EmailAddress);
            sb.Append("'>");
            sb.Append(contactUsModel.EmailAddress);
            sb.Append("</a>.");
            sb.Append("</li>");
            if (!string.IsNullOrEmpty(contactUsModel.Telephone))
            {
                sb.Append("<li>");
                sb.Append("If you'd prefer to talk my telephone number is  ");
                sb.Append(contactUsModel.Telephone);
                sb.Append("</li>");
            }
            if (!string.IsNullOrEmpty(contactUsModel.EmailAddress))
            {
                sb.Append("<li>");
                sb.Append("The Reference Number is ");
                sb.Append(contactUsModel.ReferNumber);
                sb.Append("</li>");
            }
            sb.Append("</ul>");

            sb.Append("<p>");
            sb.Append(contactUsModel.Comments);
            sb.Append("</p>");
            sb.Append("<p>Thank you,</p>");
            sb.Append("<p>");
            sb.Append(contactUsModel.Name);
            sb.Append("</p>");
            emailBody = sb.ToString();
            string recipientList = configValue.ContactUsEmailReceiver();
            emailSubject = configValue.ContactUsEmailSubject();

            SendMailMessage(configValue.EmailSender(), recipientList, "", "", emailSubject, emailBody);

        }
        public async void SendEditTeamInfoEmail(int teamId)
        {
            string strTeamName = String.Empty;
            string strAssessmentType = String.Empty;
            string strRefNumber = String.Empty;
            int assTypeID = 0;
            string strDistrictID = String.Empty;
            string strSchoolID = String.Empty;
            string SHI_url = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";
            string recepients = string.Empty;
            string mainEmail = String.Empty;
            string emailBody = String.Empty;
            string emailSubject = String.Empty;

            Team curretnTeam = await httpClient.TeamsGETAsync(teamId);
            if (curretnTeam != null)
            {
                strTeamName = curretnTeam.TeamName;
                strRefNumber = curretnTeam.ReferenceNumber;
                assTypeID = curretnTeam.AssessmentTypeId;
                strDistrictID = curretnTeam.DistrictId;
                strSchoolID = curretnTeam.SchoolId;


            }
            string SHINavigate = "<a href = " + Configuration.GetValue<string>("SHI_url") + "?refnum=" + strRefNumber + ">Access your team's assessment now</a>";
            List<LkuAssessmentType> assTypes = (await httpClient.AssessmentTypesAsync()).ToList();
            if (assTypes != null)
            {
                LkuAssessmentType assType = assTypes.FirstOrDefault(x => x.AssessmentTypeId == assTypeID);
                strAssessmentType = assType.AssessmentTypeText;
            }

            List<TeamEmail> teamMemberEmails = (await httpClient.GetTeamEmails(teamId)).ToList();
            if (teamMemberEmails != null && teamMemberEmails.Any())
            {
                mainEmail = teamMemberEmails[0].TeamMemberEmail.ToString();
                recepients = string.Join(";", teamMemberEmails.Select(x => x.TeamMemberEmail));
            }
            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(2).ConfigureAwait(false);

            if (emaiBody != null)
            {
                emailBody = string.Format(emaiBody.EmailMessage.ToString(), strTeamName, strAssessmentType, strDistrictID, strSchoolID, mainEmail, strRefNumber, SHI_url, SHINavigate);
                emailSubject = emaiBody.EmailSubject;
            }

            /// Ready to send

            SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);


        }
        public async void SendJoinTeamEmail(int teamId, string TeamName, string EmailAddress, string Message)
        {
            string recepients = string.Empty;
            string SHI_url = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";

            /// Team mebers email:
            List<TeamEmail> teamMemberEmails = (await httpClient.GetTeamEmails(teamId)).ToList();
            if (teamMemberEmails != null && teamMemberEmails.Any())
            {
                recepients = string.Join(";", teamMemberEmails.Select(x => x.TeamMemberEmail));
            }
            //Email body  JoinExistingTeam = 6
            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(6).ConfigureAwait(false);


            string emailBody = string.Format(emaiBody.EmailMessage.ToString(), TeamName, EmailAddress, Message, SHI_url, SHI_url);
            string emailSubject = emaiBody.EmailSubject;
            if (emaiBody != null)
            {
                SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);
            }

        }
        /// <summary>
        /// To call use:
        ///  EmailHelper emailHelper = new EmailHelper(Configuration,httpClient);
        ///  emailHelper.SendCreatedNewTeamEmail();
        ///  Can return true or whatever
        /// </summary>
        public async void SendCreatedNewTeamEmail(int teamId, string newRefNumber)
        {
            string strTeamName = String.Empty;
            string strRefNumber = String.Empty;

            string strAssessmentType = String.Empty;
            string SHI_url = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";
            string SHINavigate = "<a href = " + Configuration.GetValue<string>("SHI_url") + "?refnum=" + newRefNumber + ">Access your team's assessment now</a>";
            string recepients = string.Empty;

            // get Team:
            Team curretnTeam = await httpClient.TeamsGETAsync(teamId);
            if (curretnTeam != null)
            {
                strTeamName = curretnTeam.TeamName;
                strRefNumber = curretnTeam.ReferenceNumber;



            }
            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(1).ConfigureAwait(false);



            string emailBody = string.Format(emaiBody.EmailMessage.ToString(), strTeamName, strRefNumber, SHI_url, SHINavigate);
            string emailSubject = emaiBody.EmailSubject;


            ///Need Team Memebrs eamils
            ///
            List<TeamEmail> teamMemberEmails = (await httpClient.GetTeamEmails(teamId)).ToList();
            if (teamMemberEmails != null && teamMemberEmails.Any())
            {
                recepients = string.Join(";", teamMemberEmails.Select(x => x.TeamMemberEmail));
            }

            /// Ready to send

            SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);


        }
        //ForgotReferenceNumber
        public async void EmailForgotRefNumber(int teamId, string emailAddress)
        {
            string strTeamName = string.Empty;
            string strRefNumber = string.Empty;
            string recepients = emailAddress;

            Team curretnTeam = await httpClient.TeamsGETAsync(teamId);
            if (curretnTeam != null)
            {
                strTeamName = curretnTeam.TeamName;
                strRefNumber = curretnTeam.ReferenceNumber;
            }

            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(5).ConfigureAwait(false);
            string emailSubject = emaiBody.EmailSubject;

            string arg0 = strTeamName;
            string arg1 = strRefNumber;
            string arg2 = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";
            string arg3 = "<a href = " + Configuration.GetValue<string>("SHI_url") + "?refnum=" + strRefNumber + ">Access your team's assessment now</a>";

            string emailBody = string.Format(emaiBody.EmailMessage.ToString(), arg0, arg1, arg2, arg3);

            SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);


        }
        //ResetReferenceNumber
        public async void EmailResetReferenceNumber(int teamId)
        {
            string strTeamName = string.Empty;
            string strRefNumber = string.Empty;
            string recepients = string.Empty;

            Team curretnTeam = await httpClient.TeamsGETAsync(teamId);
            if (curretnTeam != null)
            {
                strTeamName = curretnTeam.TeamName;
                strRefNumber = curretnTeam.ReferenceNumber;
            }
            string arg0 = strTeamName;
            string arg1 = strRefNumber;
            string arg2 = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";
            string arg3 = "<a href = " + Configuration.GetValue<string>("SHI_url") + "?refnum=" + strRefNumber + ">Access your team's assessment now</a>";

            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(4).ConfigureAwait(false);
            string emailBody = string.Format(emaiBody.EmailMessage.ToString(), arg0, arg1, arg2, arg3);
            string emailSubject = emaiBody.EmailSubject;

            List<TeamEmail> teamMemberEmails = (await httpClient.GetTeamEmails(teamId)).ToList();
            if (teamMemberEmails != null && teamMemberEmails.Any())
            {
                //mainEmail = teamMemberEmails[0].TeamMemberEmail.ToString();
                recepients = string.Join(";", teamMemberEmails.Select(x => x.TeamMemberEmail));
            }

            SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);

        }
        public async void EmailReferenceNumber(string teamRefNumber, List<SelectListItem> teamEmails)
        {
            string strTeamName = String.Empty;
            string strRefNumber = teamRefNumber;

            string strAssessmentType = String.Empty;
            string SHI_url = "<a href = " + Configuration.GetValue<string>("SHI_url") + ">SHI Online</a>";
            string SHINavigate = "<a href = " + Configuration.GetValue<string>("SHI_url") + "?refnum=" + strRefNumber + ">Access your team's assessment now</a>";
            string recepients = string.Empty;

            ///Get email text:
            EmailDetail emaiBody = await httpClient.EmailDetailsAsync(5).ConfigureAwait(false);

            if (teamEmails != null && teamEmails.Any())
            {
                recepients = string.Join(";", teamEmails.Select(x => x.Text));
            }

            string emailBody = string.Format(emaiBody.EmailMessage.ToString(), strTeamName, strRefNumber, SHI_url, SHINavigate);
            string emailSubject = emaiBody.EmailSubject;

            SendMailMessage(configValue.EmailSender(), recepients, "", "", emailSubject, emailBody);


        }

        public void SendMailMessage(string from, string recepient, string bcc, string cc, string subject, string body)
        {
            string errMsg = "";

            if (string.IsNullOrWhiteSpace(from))
            {
                from = configValue.EmailSender();
            }
            // Instantiate a new instance of MailMessage
            using (MailMessage mMailMessage = new MailMessage())
            {
                // Set the sender address of the mail message
                mMailMessage.From = new MailAddress(from);

                // Set the recipient address of the mail message
                if (recepient.IndexOf(";") > 0)
                {
                    string[] recepientAddresses = recepient.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string address in recepientAddresses)
                        mMailMessage.To.Add(new MailAddress(address));
                }
                else
                    mMailMessage.To.Add(new MailAddress(recepient));
                // Check if the bcc value is nothing or an empty string
                if ((bcc != null) & bcc != string.Empty)
                {
                    // Set the Bcc address of the mail message
                    if (bcc.IndexOf(";") > 0)
                    {
                        string[] bccAddresses = bcc.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string address in bccAddresses)
                            mMailMessage.Bcc.Add(new MailAddress(address));
                    }
                    else
                        mMailMessage.Bcc.Add(new MailAddress(bcc));
                }
                // Check if the cc value is nothing or an empty value
                if ((cc != null) & cc != string.Empty)
                {
                    // Set the CC address of the mail message
                    if (cc.IndexOf(";") > 0)
                    {
                        string[] ccAddresses = cc.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string address in ccAddresses)
                            mMailMessage.CC.Add(new MailAddress(address));
                    }
                    else
                        mMailMessage.CC.Add(new MailAddress(cc));
                }
                // Set the subject of the mail message
                mMailMessage.Subject = subject;
                // Set the body of the mail message
                mMailMessage.Body = body;
                // Set the format of the mail message body as HTML
                mMailMessage.IsBodyHtml = true;
                // Set the priority of the mail message to normal
                mMailMessage.Priority = MailPriority.Normal;
                // Instantiate a new instance of SmtpClient
                using (SmtpClient mSmtpClient = new SmtpClient())
                {
                    // Send the mail message
                    mSmtpClient.Host = configValue.EmailServer();
                    // mSmtpClient.EnableSsl = true;
                    mSmtpClient.EnableSsl = Configuration.GetValue<bool>("EmailSettings:EnableSsl", true);
                    mSmtpClient.Send(mMailMessage);
                }
            }

        }


    }
}
