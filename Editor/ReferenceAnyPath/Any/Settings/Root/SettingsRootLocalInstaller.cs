using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using static ReferenceAnyPath.PackageConstants;

namespace ReferenceAnyPath {
    internal interface ISettingsRootLocalInstaller : ILocalInstaller { }

    internal partial class SettingsRootLocalInstaller : ISettingsRootLocalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var global = DiContainer.Global;
            global.RegisterSingle<ISettingsRootLocalInstaller, SettingsRootLocalInstaller>();
        }

        public void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            container.RegisterSingle<ISettingsRootView, SettingsRootView>();
            container.RegisterSingle<ISettingsTitleView, SettingsTitleView>(DisplayName);
            container.RegisterSingle<SettingsScrollView>();
        }
    }
}
