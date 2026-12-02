using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowSceneButtonsView : IToggleView { }

    internal class ShowSceneButtonsView : ToggleView, IShowSceneButtonsView {
        public ShowSceneButtonsView() : base(ShowSceneButtonsLabel, ShowSceneButtonsTooltip) { }
    }
}