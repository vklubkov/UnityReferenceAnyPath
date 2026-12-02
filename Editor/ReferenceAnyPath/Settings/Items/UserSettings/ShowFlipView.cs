using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowFlipView : IToggleView { }

    internal class ShowFlipView : ToggleView, IShowFlipView {
        public ShowFlipView() : base(ShowFlipLabel, ShowFlipTooltip) { }
    }
}