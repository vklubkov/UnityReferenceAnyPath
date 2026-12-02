using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IExpandEnvironmentVariablesView : IToggleView { }

    internal class ExpandEnvironmentVariablesView : ToggleView, IExpandEnvironmentVariablesView {
        public ExpandEnvironmentVariablesView()
            : base(ExpandEnvironmentVariablesLabel, ExpandEnvironmentVariablesTooltip) { }
    }

}