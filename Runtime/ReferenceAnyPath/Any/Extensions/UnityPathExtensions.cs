#if UNITY_EDITOR

using JetBrains.Annotations;
using UnityEngine;

#if UNITY_EDITOR_WIN
using System.IO;
#endif

namespace ReferenceAnyPath {
    public static class UnityPathExtensions {
        static readonly string _projectPath;

        /// Returns the Project path (Application.dataPath minus the Assets folder).
        public static string ProjectPath =>
            _projectPath ?? Application.dataPath.Remove(Application.dataPath.Length - "/Assets".Length);

        /// Replaces backslashes with forward slashes on Windows.
        /// Doesn't replace the backslashes on Unix systems,
        /// because there they are valid characters in file names.
#if UNITY_EDITOR_WIN
        public static string UnifySeparators([CanBeNull] this string path) =>
            path?.Replace(Path.DirectorySeparatorChar, '/');
#else
        public static string UnifySeparators([CanBeNull] this string path) => path;
#endif
    }
}

#endif