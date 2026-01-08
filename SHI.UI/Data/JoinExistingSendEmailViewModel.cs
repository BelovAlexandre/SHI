using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    public class JoinExistingSendEmailViewModel
    {

        private int _selectedTeamId;
        public int AssessmentTypeId { get; set; }
        public bool IsButtondisabled { get; set; }
        public string? Assessment { get; set; }
        public string? StateCode { get; set; }
        public string? DistrictId { get; set; }
        public string? SchoolId { get; set; }
        public string? EmailAddress { get; set; } = string.Empty;
        public string? Message { get; set; } = string.Empty;
        public List<TeamLight>? TeamsList { get; set; } = null;
        public int SelectedTeamId { get; set; }

    }
}
