using System.Net;
using System.Net.Mail;

namespace SHI.UI.Helper
{
    public class ErrorLogger
    {
        readonly IConfiguration _iConfig;
        ConfigValue _configValue = null;

        public ErrorLogger(IConfiguration iConfiguration)
        {
            _iConfig = iConfiguration;
            _configValue = new ConfigValue(_iConfig);
        }

        /// <summary>
        /// boolSendErrorToDB DB is not avilable yet on ARO, only email wil be used
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="ex"></param>
        /// <param name="exceptionToken"></param>
        public void LogError(Exception ex, string exceptionToken = "")
        {
            bool boolSendErrorEmail = false;
            bool boolSendErrorToDB = false;
            try
            {
                switch (_configValue.ErrorLogType().ToLower())
                {
                    case "email":
                        boolSendErrorEmail = true;
                        break;
                    case "system":
                        boolSendErrorToDB = false;
                        break;
                    case "all":
                        boolSendErrorEmail = true;
                        boolSendErrorToDB = false;
                        break;
                    default:
                        boolSendErrorEmail = true;
                        break;
                }

                if (string.IsNullOrEmpty(exceptionToken))
                {
                    exceptionToken = Guid.NewGuid().ToString().Substring(0, 10);
                }

                if (boolSendErrorEmail)
                {
                    MailException(ex, exceptionToken);
                }

                //if (boolSendErrorToDB)
                //{
                //    LogException( ex, exceptionToken);
                //}
            }
            catch
            {
                //don't catch anything here
            }
        }
        private void MailException(Exception err, string strExceptionToken)
        {
            string[] strEmailReceivers = new string[0];
            int nCount = 0;

            MailAddress mailFromAddress = new MailAddress(_configValue.EmailSender(), _configValue.AppName());
            MailMessage mailMessage = new MailMessage();
            SmtpClient client = new SmtpClient(_configValue.EmailServer());

            try
            {
                if (!String.IsNullOrEmpty(_configValue.ExeptionEmailReceiver()))
                {
                    strEmailReceivers = _configValue.ExeptionEmailReceiver().Split(';');
                }
                {
                    var withBlock = mailMessage;
                    withBlock.From = mailFromAddress;
                    withBlock.Subject = _configValue.ExeptionEmailSubject() + strExceptionToken;
                    withBlock.Body = CreateExceptionString(err);
                    withBlock.IsBodyHtml = false;
                    withBlock.BodyEncoding = System.Text.Encoding.UTF8;
                    var loopTo = strEmailReceivers.Length - 1;
                    for (nCount = 0; nCount <= loopTo; nCount++)
                        withBlock.To.Add(new MailAddress(strEmailReceivers[nCount]));
                }
                client.EnableSsl = true;
                client.Send(mailMessage);
            }
            catch (Exception)
            {

                //skip
            }
            finally
            {
                client = null;
                mailFromAddress = null;
                mailMessage = null;
            }
        }
        private void LogException(HttpContext ctx, Exception err, string strExceptionToken)
        {
            if (!String.IsNullOrEmpty(_configValue.ErrorLogAPI()))
            {
                string API_URL = _configValue.ErrorLogAPI();
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(API_URL);
                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "application/json";

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = CreateExceptionJsonString(ctx, err, strExceptionToken);
                    streamWriter.Write(json);
                }
                httpWebRequest.GetResponseAsync();
            }


        }

        private string CreateExceptionJsonString(HttpContext ctx, Exception err, string strExceptionToken)
        {
            string strReturn = "";
            strReturn += "{";
            strReturn += " \"Token\":\"" + strExceptionToken + "\", ";

            try
            {
                string errMsg = GetFullErrorMessage(err);
                strReturn += " \"ExceptionMessage\":\"" + WebUtility.UrlEncode(errMsg.Replace("'", "").Replace(@"\n", "").Replace(@"\t", "").Replace(@"\r", "").Replace(Environment.NewLine, "")) + "\", ";
            }
            catch (Exception ex)
            {
                strReturn += " \"ExceptionMessage\":\"" + string.Format("ErrorModule.CreateExceptionString Server.GetLastError exception: {0}", ex.ToString()) + "\", ";
            }
            if (!String.IsNullOrEmpty(_configValue.AppName()))
                strReturn += " \"AppName\":\"" + _configValue.AppName() + "\", ";

            try
            {
                if (ctx.User.Identity.Name != null)
                {
                    strReturn += " \"UserId\":\"" + ctx.User.Identity.Name + "\", "; //V 2.0
                }
            }
            catch
            {
                strReturn += " \"UserId\":\"" + "" + "\", ";
            }

            return strReturn;

        }

        private string CreateExceptionString(Exception err)
        {
            System.Text.StringBuilder strExceptionString = new System.Text.StringBuilder();
            Exception objException = err;

            try
            {
                if (_configValue.AppName() != null)
                {
                    strExceptionString.AppendLine(string.Format("AppName: {0}", _configValue.AppName()));
                }
                else { strExceptionString.AppendLine("AppName: Not found"); }

                try
                {


                    if (objException.Message != null)
                        strExceptionString.AppendLine(string.Format("Exception Message: {0}", GetFullErrorMessage(objException)));
                    else
                        strExceptionString.AppendLine("Exception Message: null");
                    if (objException.Source != null)
                        strExceptionString.AppendLine(string.Format("Source: {0}", objException.Source));
                    else
                        strExceptionString.AppendLine("Source: null");
                    if (objException.TargetSite != null)
                    {
                        strExceptionString.AppendLine(string.Format("TargetSite: {0}", objException.TargetSite.ToString()));
                        strExceptionString.AppendLine();
                    }
                    else
                        strExceptionString.AppendLine("TargetSite: null");
                    if (objException.StackTrace != null)
                    {
                        strExceptionString.AppendLine("Stack Trace:");
                        strExceptionString.AppendLine(objException.StackTrace);
                        strExceptionString.AppendLine();
                    }
                    else
                        strExceptionString.AppendLine("Stack Trace: null");
                }
                catch (Exception)
                {
                    strExceptionString.AppendLine("User Id: null");
                }
                return strExceptionString.ToString();
            }

            catch (Exception ex)
            {

                strExceptionString.AppendLine(string.Format("ErrorModule.CreateExceptionString exception: {0}", ex.ToString()));
                return strExceptionString.ToString();
            }
            finally
            {
                objException = null;
                strExceptionString = null;
            }
        }

        public static string GetFullErrorMessage(Exception ex)
        {
            string errMsg = ex.Message;
            if (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message))
            {
                errMsg = errMsg + ". " + ex.InnerException.Message;
            }
            if (ex.InnerException != null && ex.InnerException.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.InnerException.Message))
            {
                errMsg = errMsg + ". " + ex.InnerException.InnerException.Message;
            }
            return errMsg;
        }
    }
}
