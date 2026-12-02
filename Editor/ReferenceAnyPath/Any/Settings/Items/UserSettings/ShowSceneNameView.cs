using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowSceneNameView : IToggleView { }

    internal class ShowSceneNameView : ToggleView, IShowSceneNameView {
        public ShowSceneNameView() : base(ShowSceneNameLabel, ShowSceneNameTooltip) { }
    }
}