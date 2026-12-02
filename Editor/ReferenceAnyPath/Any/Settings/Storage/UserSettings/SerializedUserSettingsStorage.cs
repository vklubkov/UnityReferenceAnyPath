using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IUserSettingsStorage : ISettingsStorage { }

    internal class SerializedUserSettingsStorage
        : SerializedStorage<ScriptableUserSettingsStorage>, IUserSettingsStorage {
        public SerializedUserSettingsStorage(ScriptableUserSettingsStorage storage)
            : base(storage) => storage.name = UndoName;
    }
}