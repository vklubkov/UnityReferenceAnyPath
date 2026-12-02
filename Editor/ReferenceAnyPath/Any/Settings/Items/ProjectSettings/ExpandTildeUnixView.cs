using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IExpandTildeUnixView : IToggleView { }

    internal class ExpandTildeUnixView : ToggleView, IExpandTildeUnixView {
        public ExpandTildeUnixView() : base(ExpandTildeUnixLabel, ExpandTildeUnixTooltip) { }
    }
}