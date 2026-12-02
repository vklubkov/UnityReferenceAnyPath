using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IExpandSymlinksView : IToggleView { }

    internal class ExpandSymlinksView : ToggleView, IExpandSymlinksView {
        public ExpandSymlinksView() : base(ExpandSymlinksLabel, ExpandSymlinksTooltip) { }
    }
}