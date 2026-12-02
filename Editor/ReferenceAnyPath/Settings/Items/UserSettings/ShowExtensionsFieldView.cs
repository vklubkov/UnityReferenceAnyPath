using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IShowExtensionsFieldView : IToggleView { }

    internal class ShowExtensionsFieldView : ToggleView, IShowExtensionsFieldView {
        public ShowExtensionsFieldView() : base(ShowExtensionsFieldLabel, ShowExtensionsFieldTooltip) { }
    }
}