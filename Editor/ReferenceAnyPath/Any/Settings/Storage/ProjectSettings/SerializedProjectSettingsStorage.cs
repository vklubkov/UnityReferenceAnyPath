using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IProjectSettingsStorage : ISettingsStorage { }

    internal class SerializedProjectSettingsStorage
        : SerializedStorage<ScriptableProjectSettingsStorage>, IProjectSettingsStorage {
        public SerializedProjectSettingsStorage(ScriptableProjectSettingsStorage storage)
            : base(storage) => storage.name = UndoName;
    }
}