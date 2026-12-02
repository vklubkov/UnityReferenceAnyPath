using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowShortScenePathView : IToggleView { }

    internal class ShowShortScenePathView : ToggleView, IShowShortScenePathView {
        public ShowShortScenePathView() : base(ShowShortScenePathLabel, ShowShortScenePathTooltip) { }
    }
}