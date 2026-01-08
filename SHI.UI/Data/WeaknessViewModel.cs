using SHI.UI.Services.Base;
using System.Drawing.Text;

namespace SHI.UI.Data
{
    public class WeaknessViewModel
    {
        private List<WeaknessDTO>? _weaknesses = new List<WeaknessDTO>();
        public virtual ICollection<WeaknessDTO>? Weaknesses { 
            get => _weaknesses;
            set
            {
                 _weaknesses = (List<WeaknessDTO>?)value;
                AddWeaknessButtonVisible = _weaknesses.Count <= 10;
                NextWeaknessNo = (byte)(_weaknesses.Count + 1);
            } 
        }
        public bool AddWeaknessButtonVisible;
        public byte NextWeaknessNo { get; set; }
    }
}
