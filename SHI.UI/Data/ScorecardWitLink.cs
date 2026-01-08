namespace SHI.UI.Data
{
    public class ScorecardWitLink
    {
        public Int16 QuestionNo { get; set; }
        public string? DispQuestion { get; set; } = null!;
        public int? QuestionID { get; set; }
        public string? QuestionLink { get; set; } = null!;
        public string? Score { get; set; } = null!;
       
        private string? _score;
        public string? Points { get; set; } = null!;
        public string? BckgrColor { get; set; } = null!;

    }
}
