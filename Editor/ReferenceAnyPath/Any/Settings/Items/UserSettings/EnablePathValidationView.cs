using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IEnablePathValidationView : IToggleView { }

    internal class EnablePathValidationView : ToggleView, IEnablePathValidationView {
        public EnablePathValidationView() : base(EnablePathValidationLabel, EnablePathValidationTooltip) { }
    }
}