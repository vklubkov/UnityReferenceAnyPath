using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IAlignContentView : IToggleView { }

    internal class AlignContentView : ToggleView, IAlignContentView {
        public AlignContentView() : base(AlignContentLabel, AlignContentTooltip) { }
    }
}