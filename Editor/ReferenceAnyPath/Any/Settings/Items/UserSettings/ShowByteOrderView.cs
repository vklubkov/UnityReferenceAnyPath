using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowByteOrderView : IToggleView { }

    internal class ShowByteOrderView : ToggleView, IShowByteOrderView {
        public ShowByteOrderView() : base(ShowByteOrderLabel, ShowByteOrderTooltip) { }
    }
}