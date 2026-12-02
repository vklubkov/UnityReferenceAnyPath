using UnityEditor;
using UnityEngine;
using static ReferenceAnyPath.PackageConstants;
using static UnityEditor.FilePathAttribute.Location;

namespace ReferenceAnyPath {
    [FilePath("Packages/" + TechnicalName + "/Preferences.asset", PreferencesFolder)]
    internal class ScriptablePreferencesStorage : ScriptableStorage<ScriptablePreferencesStorage> {
        public const string EnableSwapAssetsPropertyName = nameof(_enableSwapAssets);
        public const string ShowLinkCursorPropertyName = nameof(_showLinkCursor);

        [SerializeField] bool _enableSwapAssets;
        [SerializeField] bool _showLinkCursor;
    }
}