using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IPreferencesStorage : ISettingsStorage { }

    internal class SerializedPreferencesStorage
        : SerializedStorage<ScriptablePreferencesStorage>, IPreferencesStorage {
        public SerializedPreferencesStorage(ScriptablePreferencesStorage storage)
            : base(storage) => storage.name = UndoName;
    }
}