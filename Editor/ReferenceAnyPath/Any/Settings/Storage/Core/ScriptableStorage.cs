using UnityEditor;

namespace ReferenceAnyPath {
    internal abstract class ScriptableStorage<T> : ScriptableSingleton<T> where T : ScriptableStorage<T> {
        void OnEnable() => name = string.IsNullOrEmpty(name) ? typeof(T).Name : name;
        public void SaveToDisk() => Save(true);
    }
}