using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowRuntimePathView : IToggleView { }

    internal class ShowRuntimePathView : ToggleView, IShowRuntimePathView {
        public ShowRuntimePathView() : base(ShowRuntimePathLabel, ShowRuntimePathTooltip) { }
    }
}