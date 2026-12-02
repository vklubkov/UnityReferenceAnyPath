using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IEnableSwapAssetsView : IToggleView { }

    internal class EnableSwapAssetsView : ToggleView, IEnableSwapAssetsView {
        public EnableSwapAssetsView() : base(EnableSwapAssetsLabel, EnableSwapAssetsTooltip) { }
    }
}