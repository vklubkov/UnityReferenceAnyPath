using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowBannerView : IToggleView { }

    internal class ShowBannerView : ToggleView, IShowBannerView {
        public ShowBannerView() : base(ShowBannerLabel, ShowBannerTooltip) { }
    }
}