namespace SHI.UI.Helper
{
    public class ConfigValue
    {
        readonly IConfiguration _iConfig;
        public ConfigValue(IConfiguration iConfiguration)
        {
            _iConfig = iConfiguration;
        }
        public string show_banner()
        {
            return _iConfig.GetValue<string>("show_banner");
        }
        public string ErrorLogType()
        {
            return _iConfig.GetSection("ERROR_LOG_TYPE").Value.ToString();

        }
        public string ErrorLogAPI()
        {

            return _iConfig.GetSection("ERROR_LOG_API").Value.ToString();
        }
        public string AppName()
        {

            return _iConfig.GetValue<string>("APP_NAME");
        }
        public string EmailSender()
        {
            return _iConfig.GetSection("EmailSettings:EMAIL_SENDER").Value.ToString();
        }
        public string ExeptionEmailSubject()
        {
            return _iConfig.GetSection("EmailSettings:EXCEPTION_EMAIL_SUBJECT").Value.ToString();

        }
        public string ExeptionEmailReceiver()
        {
            return _iConfig.GetSection("EmailSettings:EXCEPTION_EMAIL_RECEIVER").Value.ToString();

        }
        public string ContactUsEmailReceiver()
        {
            return _iConfig.GetSection("EmailSettings:CONTACT_US_EMAIL_RECEIVER").Value.ToString();

        }
        public string ContactUsEmailSubject()
        {
            return _iConfig.GetSection("EmailSettings:CONTACT_US_EMAIL_SUBJECT").Value.ToString();

        }
        public string EmailServer()
        {
            return _iConfig.GetSection("EmailSettings:EMAIL_SERVER").Value.ToString();

        }
        public string SurveyEmailReceiver()
        {
            return _iConfig.GetSection("EmailSettings:SURVEY_EMAIL_RECEIVER").Value.ToString();

        }

    }
}
