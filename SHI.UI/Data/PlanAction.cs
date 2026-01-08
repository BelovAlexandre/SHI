namespace SHI.UI.Data
{
    public class PlanAction
    {

        public byte ActionNumber { get; set; }
        public string? ActionText { get; set; }
        public string? ActionDisplayText { get; set; }  // Action + ActionNumber
        public byte? ModuleId { get; set; } = null;
        public bool hideAddStepButton { get; set; } = false;
        public virtual ICollection<PlanActionStep>? ActionSteps { get; set; }
    }
}
