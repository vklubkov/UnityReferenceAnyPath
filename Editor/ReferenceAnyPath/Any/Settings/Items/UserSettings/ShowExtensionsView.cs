using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowExtensionsView : IToggleView { }

    internal class ShowExtensionsView : ToggleView, IShowExtensionsView {
        public ShowExtensionsView() : base(ShowExtensionsLabel, ShowExtensionsTooltip) { }
    }
}