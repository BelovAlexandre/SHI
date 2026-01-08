namespace SHI.UI.Data
{
    public class JoinExistingViewModel
    {

        public string? StateCode { get; set; }
        public string? DistrictId { get; set; }
        public string? SchoolId { get; set; }
        public bool SchoolIDdisabled { get; set; }
        public bool DistrictIdDdisabled { get; set; }
        public bool StateDdisabled { get; set; }

        //public int AssessmentTypeId { get; set; } = 1;
        public int AssessmentTypeId
        {
            get => _assessmentTypeId;
            set
            {
                _assessmentTypeId = value;
                if (_assessmentTypeId == 1)
                {
                    SchoolIDdisabled = false;
                    DistrictIdDdisabled = false;
                    StateDdisabled = false;
                }
                if (_assessmentTypeId == 3)
                {
                    StateCode = "0";
                    StateDdisabled = true;
                    DistrictId = string.Empty;
                    DistrictIdDdisabled = true;
                    SchoolId = string.Empty;
                    SchoolIDdisabled = true;

                }
                if (_assessmentTypeId == 2)
                {
                    SchoolId = string.Empty;
                    SchoolIDdisabled = true;
                    DistrictIdDdisabled = false;
                    StateDdisabled = false;
                }
                if (_assessmentTypeId == 0)
                {
                    SchoolIDdisabled = false;
                    DistrictIdDdisabled = false;
                    StateDdisabled = false;
                }

            }



        }
        private int _assessmentTypeId;

    }
}
