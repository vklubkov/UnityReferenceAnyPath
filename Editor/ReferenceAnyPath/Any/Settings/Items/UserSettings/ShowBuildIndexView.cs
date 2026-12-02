using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowBuildIndexView : IToggleView { }

    internal class ShowBuildIndexView : ToggleView, IShowBuildIndexView {
        public ShowBuildIndexView() : base(ShowBuildIndexLabel, ShowBuildIndexTooltip) { }
    }
}