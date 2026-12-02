using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowRelativePathView : IToggleView { }

    internal class ShowRelativePathView : ToggleView, IShowRelativePathView {
        public ShowRelativePathView() : base(ShowRelativePathLabel, ShowRelativePathTooltip) { }
    }
}