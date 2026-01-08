using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    public class ActionsViewModel
    {
        public byte ActionNo { get; set; }
        public string? ActionText { get; set; }
        public bool Priority { get; set; }
        // disply "Yes" if true, "No' overwise
        public string PriorityText { get; set; } = string.Empty;
        public virtual ICollection<WeaknessDTO>? Weaknesses { get; set; }
        // Rankings need to be filled from actionsLookups on load
        private byte _importance;
        private byte _cost;
        private byte _time;
        private byte _committment;
        private byte _feasibility;

        public byte Importance
        {
            get => _importance;
            set
            {
                _importance = value;
                UpdateTotal();
            }
        }
        public byte Cost
        {
            get => _cost;
            set
            {
                _cost = value;
                UpdateTotal();
            }
        }
        public byte Time
        {
            get => _time;
            set
            {
                _time = value;
                UpdateTotal();
            }
        }
        public byte Committment
        {
            get => _committment;
            set
            {
                _committment = value;
                UpdateTotal();
            }
        }
        public byte Feasibility
        {
            get => _feasibility;
            set
            {
                _feasibility = value;
                UpdateTotal();
            }
        }
        // calculate here
        public byte Total { get; set; }
        public string ImportanceText { get; set; } = string.Empty;
        public string CostText { get; set; } = string.Empty;
        public string TimeText { get; set; } = string.Empty;
        public string CommittmentText { get; set; } = string.Empty;
        public string FeasibilityText { get; set; } = string.Empty;
        private void UpdateTotal()
        {
            Total = (byte)(Importance + Cost + Time + Committment + Feasibility);

        }
        public bool IsNewAction { get; set; } = false;

    }
}
