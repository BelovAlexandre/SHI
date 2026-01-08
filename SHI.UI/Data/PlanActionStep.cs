namespace SHI.UI.Data
{
    public class PlanActionStep
    {
        public byte RelatedActionNumber { get; set; }
        public byte? StepNumber { get; set; } = null;
        public byte? ModuleId { get; set; } = null;
        public string? StepText { get; set; }
        public string? ByWhom { get; set; }
        public DateTime? StepDate { get; set; } = null;

        //methods below are to clone and track original state of plan action step. this is to enhance the UI so we don't have to reload data
        public PlanActionStep CloneActionStep()
        {
            return new PlanActionStep()
            {
                // Clone all properties
                StepText = this.StepText,
                ByWhom = this.ByWhom,
                StepDate = this.StepDate,
            };
        }

        //restore to original state
        public void RestoreActionStep(PlanActionStep source)
        {
            this.StepText = source.StepText;
            this.ByWhom = source.ByWhom;
            this.StepDate = source.StepDate;
        }

        //compare object
        public override bool Equals(object obj)
        {
            var step = obj as PlanActionStep;
            if (step == null) return false;

            return this.StepText == step.StepText &&
                   this.ByWhom == step.ByWhom &&
                   this.StepDate == step.StepDate;
        }

    }
}
