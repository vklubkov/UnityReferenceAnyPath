using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowLinkCursorView : IToggleView { }

    internal class ShowLinkCursorView : ToggleView, IShowLinkCursorView {
        public ShowLinkCursorView() : base(ShowLinkCursorLabel, ShowLinkCursorTooltip) { }
    }
}