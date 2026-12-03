#if UNITY_EDITOR

using System.Collections.Generic;

namespace ReferenceAnyPath {
    public static class ExtensionExtensions {
        /// Gets all extensions from the last element of the specified path.
        public static string[] GetAllExtensionsFromPath(this string path) {
            var extensions = new List<string>();
            for (var i = path.Length - 1; i >= 0; i--) {
                if (path[i] == '/')
                    break;

                if (path[i] != '.')
                    continue;

                var extension = path.Substring(startIndex: i + 1);
                if (extension == "")
                    continue;

                extensions.Add(extension.ToLowerInvariant());
            }

            return extensions.ToArray();
        }
    }
}

#endif