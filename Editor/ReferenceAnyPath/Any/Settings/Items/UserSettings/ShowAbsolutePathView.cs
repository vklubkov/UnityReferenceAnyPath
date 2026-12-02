using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowAbsolutePathView : IToggleView { }

    internal class ShowAbsolutePathView : ToggleView, IShowAbsolutePathView {
        public ShowAbsolutePathView() : base(ShowAbsolutePathLabel, ShowAbsolutePathTooltip) { }
    }
}