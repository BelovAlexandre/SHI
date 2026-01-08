using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    public class StrengthsViewModel
    {
        private List<StrengthDTO>? _strengths = new List<StrengthDTO>();
        public ICollection<StrengthDTO> Strengths
        {
            get => _strengths;
            set
            {
                _strengths = (List<StrengthDTO>?)value;
                AddStrengthButtonVisible = _strengths.Count <= 10;
                NextStrengthNo = (byte)(_strengths.Count + 1);
            }
        }
        public bool AddStrengthButtonVisible;
        public byte NextStrengthNo { get; set; }
    }
}
