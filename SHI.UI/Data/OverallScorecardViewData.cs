namespace SHI.UI.Data
{
    public class OverallScorecardViewData
    {
        public byte ModuleId { get; set; }
        public string ModuleAbbr { get; set; } = null!;
        public string Module { get; set; } = null!;
        public int _score;
        public int? Score 
        {
            get => _score;
            set
            {
                _score = (int)value;
                if (_score>= 0 & _score<= 20)
                {
                    col0_20 = "<i class=\"fa-solid fa-check\"></i>";
                }
                if (_score >= 21 & _score <= 40)
                {
                    col21_40 = "<i class=\"fa-solid fa-check\"></i>";
                }
                if (_score >= 41 & _score <= 60)
                {
                    col41_60 = "<i class=\"fa-solid fa-check\"></i>";
                }
                if (_score >= 61 & _score <= 80)
                {
                    col61_80 = "<i class=\"fa-solid fa-check\"></i>";
                }
                if (_score >= 81 & _score <= 100)
                {
                    col81_100 = "<i class=\"fa-solid fa-check\"></span>";
                }
            }
        }
        public string? Status { get; set; } = null!;
       
        public string? col0_20 { get; set; } = null!;
        public string? col21_40 { get; set; } = null!;
        public string? col41_60 { get; set; } = null!;
        public string? col61_80 { get; set; } = null!;
        public string? col81_100 { get; set; } = null!;

    }
}
