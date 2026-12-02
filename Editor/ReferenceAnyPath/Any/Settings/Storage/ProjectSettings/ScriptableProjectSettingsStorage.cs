using UnityEditor;
using UnityEngine;
using static ReferenceAnyPath.PackageConstants;
using static UnityEditor.FilePathAttribute.Location;

namespace ReferenceAnyPath {
    [FilePath("ProjectSettings/Packages/" + TechnicalName + "/ProjectSettings.asset", ProjectFolder)]
    internal class ScriptableProjectSettingsStorage : ScriptableStorage<ScriptableProjectSettingsStorage> {
        public const string ExpandTildeUnixPropertyName = nameof(_expandTildeUnix);
        public const string ExpandTildeWindowsPropertyName = nameof(_expandTildeWindows);
        public const string ExpandEnvironmentVariablesPropertyName = nameof(_expandEnvironmentVariables);
        public const string ExpandSymlinksPropertyName = nameof(_expandSymlinks);
        public const string ReportErrorsOnBuildPropertyName = nameof(_reportErrorsOnBuild);

        #pragma warning disable CS0414
        [SerializeField] bool _expandTildeUnix = true;
        [SerializeField] bool _expandTildeWindows = true;
        [SerializeField] bool _expandEnvironmentVariables = true;
        [SerializeField] bool _expandSymlinks = true;
        [SerializeField] bool _reportErrorsOnBuild = true;
        #pragma warning restore CS0414
    }
}
