using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using static ReferenceAnyPath.DiContainer;

namespace ReferenceAnyPath {
    internal partial class PackageSettingsLocalInstaller : LocalInstaller {
        [OnCodeLoaded]
        static void Register() => Global.RegisterSingle<PackageSettingsLocalInstaller>();

        public PackageSettingsLocalInstaller(
            ICoreLocalInstaller coreLocalInstaller,
            IUserSettingsLocalInstaller userSettingsLocalInstaller,
            IProjectSettingsLocalInstaller projectSettingsLocalInstaller,
            IPreferencesLocalInstaller preferencesLocalInstaller,
            ISettingsRootLocalInstaller settingsRootLocalInstaller)
            : base(new ILocalInstaller[] {
                coreLocalInstaller,
                userSettingsLocalInstaller,
                projectSettingsLocalInstaller,
                preferencesLocalInstaller,
                settingsRootLocalInstaller
            }) { }

        public override void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            base.Register(container, pathTraits, property);
            container.RegisterSingle<IPackageSettingsPresenter, PackageSettingsPresenter>();
        }
    }
}