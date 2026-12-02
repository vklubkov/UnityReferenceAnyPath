using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowAssetView : IToggleView { }

    internal class ShowAssetView : ToggleView, IShowAssetView {
        public ShowAssetView() : base(ShowAssetLabel, ShowAssetTooltip) { }
    }
}