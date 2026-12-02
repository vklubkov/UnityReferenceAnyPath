using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IReportErrorsOnBuildView : IToggleView { }

    internal class ReportErrorsOnBuildView : ToggleView, IReportErrorsOnBuildView {
        public ReportErrorsOnBuildView() : base(ReportErrorsOnBuildLabel, ReportErrorsOnBuildTooltip) { }
    }
}