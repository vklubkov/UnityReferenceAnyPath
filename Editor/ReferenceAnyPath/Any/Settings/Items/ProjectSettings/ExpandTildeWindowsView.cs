using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IExpandTildeWindowsView : IToggleView { }

    internal class ExpandTildeWindowsView : ToggleView, IExpandTildeWindowsView {
        public ExpandTildeWindowsView() : base(ExpandTildeWindowsLabel, ExpandTildeWindowsTooltip) { }
    }
}