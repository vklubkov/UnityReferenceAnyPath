using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowAssetPathView : IToggleView { }

    internal class ShowAssetPathView : ToggleView, IShowAssetPathView {
        public ShowAssetPathView() : base(ShowAssetPathLabel, ShowAssetPathTooltip) { }
    }
}