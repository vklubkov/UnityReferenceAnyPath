using UnityEditor;
using UnityEngine;
using static ReferenceAnyPath.PackageConstants;
using static UnityEditor.FilePathAttribute.Location;

namespace ReferenceAnyPath {
    [FilePath("UserSettings/Packages/" + TechnicalName + "/UserSettings.asset", ProjectFolder)]
    internal class ScriptableUserSettingsStorage : ScriptableStorage<ScriptableUserSettingsStorage> {
        public const string ShowBannerPropertyName = nameof(_showBanner);
        public const string AlignContentPropertyName = nameof(_alignContent);
        public const string ShowExtensionsFieldPropertyName = nameof(_showExtensionsField);
        public const string ShowExtensionsPropertyName = nameof(_showExtensions);
        public const string ShowAbsolutePathPropertyName = nameof(_showAbsolutePath);
        public const string ShowRelativePathPropertyName = nameof(_showRelativePath);
        public const string ShowAssetPathPropertyName = nameof(_showAssetPath);
        public const string ShowAssetPropertyName = nameof(_showAsset);
        public const string ShowPackagePathPropertyName = nameof(_showPackagePath);
        public const string ShowRuntimePathPropertyName = nameof(_showRuntimePath);
        public const string ShowLongScenePathPropertyName = nameof(_showLongScenePath);
        public const string ShowShortScenePathPropertyName = nameof(_showShortScenePath);
        public const string ShowSceneNamePropertyName = nameof(_showSceneName);
        public const string ShowBuildIndexPropertyName = nameof(_showBuildIndex);
        public const string ShowSceneButtonsPropertyName = nameof(_showSceneButtons);
        public const string ShowDimensionsPropertyName = nameof(_showDimensions);
        public const string ShowBitsPropertyName = nameof(_showBits);
        public const string ShowByteOrderPropertyName = nameof(_showByteOrder);
        public const string ShowFlipPropertyName = nameof(_showFlip);
        public const string EnablePathValidationPropertyName = nameof(_enablePathValidation);

        #pragma warning disable CS0414
        [SerializeField] bool _showBanner = true;
        [SerializeField] bool _alignContent = true;
        [SerializeField] bool _showExtensionsField = true;
        [SerializeField] bool _showExtensions = true;
        [SerializeField] bool _showAbsolutePath = true;
        [SerializeField] bool _showRelativePath = true;
        [SerializeField] bool _showAssetPath = true;
        [SerializeField] bool _showAsset = true;
        [SerializeField] bool _showPackagePath = true;
        [SerializeField] bool _showRuntimePath = true;
        [SerializeField] bool _showLongScenePath = true;
        [SerializeField] bool _showShortScenePath = true;
        [SerializeField] bool _showSceneName = true;
        [SerializeField] bool _showBuildIndex = true;
        [SerializeField] bool _showSceneButtons = true;
        [SerializeField] bool _showDimensions = true;
        [SerializeField] bool _showBits = true;
        [SerializeField] bool _showByteOrder = true;
        [SerializeField] bool _showFlip = true;
        [SerializeField] bool _enablePathValidation = true;
        #pragma warning restore CS0414
    }
}