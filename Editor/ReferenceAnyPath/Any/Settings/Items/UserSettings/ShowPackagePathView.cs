using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowPackagePathView : IToggleView { }

    internal class ShowPackagePathView : ToggleView, IShowPackagePathView {
        public ShowPackagePathView() : base(ShowPackagePathLabel, ShowPackagePathTooltip) { }
    }
}