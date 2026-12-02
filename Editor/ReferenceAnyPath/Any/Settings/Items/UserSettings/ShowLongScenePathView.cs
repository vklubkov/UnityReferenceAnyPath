using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowLongScenePathView : IToggleView { }

    internal class ShowLongScenePathView : ToggleView, IShowLongScenePathView {
        public ShowLongScenePathView() : base(ShowLongScenePathLabel, ShowLongScenePathTooltip) { }
    }
}