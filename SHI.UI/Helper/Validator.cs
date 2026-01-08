using System.Text.RegularExpressions;


namespace SHI.UI.Helper
{

    public static class Validator
    {

        public static Regex _regex = new Regex(@"^[A-Za-z0-9](([_\.\-]?[a-zA-Z0-9]+)*)@([A-Za-z0-9]+)(([\.\-]?[a-zA-Z0-9]+)*)\.([A-Za-z]{2,})$", RegexOptions.CultureInvariant | RegexOptions.Singleline);

        public static bool IsValidEmailFormat(string emailInput)
        {
            return _regex.IsMatch(emailInput);
        }

    }

}
