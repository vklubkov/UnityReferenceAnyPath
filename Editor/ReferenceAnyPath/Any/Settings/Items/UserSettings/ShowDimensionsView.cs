using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowDimensionsView : IToggleView { }

    internal class ShowDimensionsView : ToggleView, IShowDimensionsView {
        public ShowDimensionsView() : base(ShowDimensionsLabel, ShowDimensionsTooltip) { }
    }
}