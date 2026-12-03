using System;

namespace ReferenceAnyPath {
    public static class Paths {
#if UNITY_EDITOR

        /// Collapses multiple consecutive slashes into a single slash.<br/>
        /// Removes all slashes from the beginning and end of the path.<br/>
        /// Don't use it with absolute UNC and UNIX paths.
        public static string CollapseSeparators(this string path) {
#if UNITY_EDITOR_WIN
            var split = path.Split(new []{ '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
#else
            var split = path.Split(new []{ '/' }, StringSplitOptions.RemoveEmptyEntries);
#endif
            return string.Join('/', split);
        }

        /// Packs the path value for a serialized field or SerializedProperty.<br/><br/>
        /// <c>allowEmpty</c> should be <c>true</c> for relative and runtime paths.
        public static string PackSerialized(this string unpacked, bool allowEmpty = false) {
            if (unpacked == null)
                return "";

            if (allowEmpty && unpacked == "")
                return ".";

            return unpacked;
        }

#endif

        /// Extracts the path value from a serialized field or SerializedProperty.<br/><br/>
        /// <c>allowEmpty</c> should be <c>true</c> for relative and runtime paths.
        public static string UnpackSerialized(this string packed, bool allowEmpty = false) {
            if (string.IsNullOrEmpty(packed))
                return null;

            if (allowEmpty && packed == ".")
                return "";

            return packed;
        }
    }
}