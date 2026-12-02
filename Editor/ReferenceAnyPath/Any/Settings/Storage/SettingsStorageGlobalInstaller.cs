using System;
using Unity.Scripting.LifecycleManagement;

namespace ReferenceAnyPath {
    internal static partial class SettingsStorageGlobalInstaller {
        [OnCodeInitializing] // Because storages should be deserialized before accessing
        static void Register() {
            var container = DiContainer.Global;

            container.RegisterSingle<
                IUserSettingsStorage, SerializedUserSettingsStorage>(
                ScriptableUserSettingsStorage.instance);

            container.RegisterSingleInCollection<IDisposable, SerializedUserSettingsStorage>();

            container.RegisterSingle<
                IProjectSettingsStorage, SerializedProjectSettingsStorage>(
                ScriptableProjectSettingsStorage.instance);

            container.RegisterSingleInCollection<IDisposable, SerializedProjectSettingsStorage>();

            container.RegisterSingle<
                IPreferencesStorage, SerializedPreferencesStorage>(
                ScriptablePreferencesStorage.instance);

            container.RegisterSingleInCollection<IDisposable, SerializedPreferencesStorage>();
        }
    }
}