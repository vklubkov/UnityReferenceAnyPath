using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowBitsView : IToggleView { }

    internal class ShowBitsView : ToggleView, IShowBitsView {
        public ShowBitsView() : base(ShowBitsLabel, ShowBitsTooltip) { }
    }
}