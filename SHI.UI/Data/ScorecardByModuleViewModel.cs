using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    public class ScorecardByModuleViewModel
    {
        public List<ScorecardWitLink> scorecardWitLinks { get; set; }
        public string Fraction { get; set; } = string.Empty;
        public string percent { get; set; } = string.Empty;
    }
}
