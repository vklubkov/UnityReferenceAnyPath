using System;
using System.Collections.Generic;
using UnityEditor;

namespace ReferenceAnyPath {
    internal interface ISettingsStorage {
        SerializedObject SerializedObject { get; }
        bool Contains<T>(string key);
        SerializedProperty Get(string key);
        bool Set<T>(string key, T value, T defaultValue = default);
        T Get<T>(string key, T defaultValue = default);
        void Save();
    }

    internal abstract class SerializedStorage<TStorage> : IDisposable, ISettingsStorage
            where TStorage : ScriptableStorage<TStorage> {
        readonly TStorage _storage;
        readonly SerializedObject _serialized;
        readonly Dictionary<string, SerializedProperty> _cached = new();

        bool _isDisposed;

        public SerializedObject SerializedObject => _serialized;

        protected SerializedStorage(TStorage storage) {
            _storage = storage;
            _serialized = new SerializedObject(storage);
        }

        public void Dispose() {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _cached.Clear();
            _serialized.Dispose();
        }

        public bool Contains<T>(string key) {
            if (string.IsNullOrEmpty(key))
                return false;

            if (_isDisposed)
                return false;

            if (_cached.TryGetValue(key, out var property))
                return property.boxedValue is T;

            property = _serialized.FindProperty(key);
            if (property == null)
                return false;

            _cached[key] = property;
            return property.boxedValue is T;
        }

        public SerializedProperty Get(string key) {
            if (string.IsNullOrEmpty(key))
                return null;

            if (_isDisposed)
                return null;

            if (_cached.TryGetValue(key, out var property))
                return property;

            property = _serialized.FindProperty(key);
            if (property == null)
                return null;

            _cached[key] = property;
            return property;
        }

        public bool Set<T>(string key, T value, T defaultValue = default) {
            if (string.IsNullOrEmpty(key))
                return false;

            if (_isDisposed)
                return false;

            if (!_cached.TryGetValue(key, out var property)) {
                property = _serialized.FindProperty(key);
                if (property == null)
                    return false;

                _cached[key] = property;
            }

            property.boxedValue = value;
            return true;
        }

        public T Get<T>(string key, T defaultValue = default) {
            if (string.IsNullOrEmpty(key))
                return defaultValue;

            if (_isDisposed)
                return defaultValue;

            if (!_cached.TryGetValue(key, out var property)) {
                property = _serialized.FindProperty(key);
                if (property == null)
                    return defaultValue;

                _cached[key] = property;
            }

            if (property.boxedValue is not T value)
                return defaultValue;

            return value;
        }

        public void Save() {
            if (_isDisposed)
                return;

            if (!_serialized.ApplyModifiedProperties())
                return;

            _storage.SaveToDisk();
        }
    }
}