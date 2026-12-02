using System;
using UnityEditor;
using static ReferenceAnyPath.ScriptableUserSettingsStorage;
using static ReferenceAnyPath.ScriptableProjectSettingsStorage;
using static ReferenceAnyPath.ScriptablePreferencesStorage;

namespace ReferenceAnyPath {
    internal interface IPackageSettingsPresenter : IDisposable {
        void Bind();
    }

    internal sealed class PackageSettingsPresenter : IPackageSettingsPresenter {
        readonly IUserSettingsStorage _userSettingsStorage;
        readonly IProjectSettingsStorage _projectSettingsStorage;
        readonly IPreferencesStorage _preferencesStorage;
        readonly ISettingsRootView _settingsRootView;
        readonly ISettingsTitleView _settingsTitleView;
        readonly IShowBannerView _showBannerView;
        readonly IAlignContentView _alignContentView;
        readonly IShowExtensionsFieldView _showExtensionsFieldView;
        readonly IShowExtensionsView _showExtensionsView;
        readonly IShowAbsolutePathView _showAbsolutePathView;
        readonly IShowRelativePathView _showRelativePathView;
        readonly IShowAssetPathView _showAssetPathView;
        readonly IShowAssetView _showAssetView;
        readonly IShowPackagePathView _showPackagePathView;
        readonly IShowRuntimePathView _showRuntimePathView;
        readonly IShowLongScenePathView _showLongScenePathView;
        readonly IShowShortScenePathView _showShortScenePathView;
        readonly IShowSceneNameView _showSceneNameView;
        readonly IShowBuildIndexView _showBuildIndexView;
        readonly IShowSceneButtonsView _showSceneButtonsView;
        readonly IShowDimensionsView _showDimensionsView;
        readonly IShowBitsView _showBitsView;
        readonly IShowByteOrderView _showByteOrderView;
        readonly IShowFlipView _showFlipView;
        readonly IEnablePathValidationView _enablePathValidationView;
        readonly IExpandTildeUnixView _expandTildeUnixView;
        readonly IExpandTildeWindowsView _expandTildeWindowsView;
        readonly IExpandEnvironmentVariablesView _expandEnvironmentVariablesView;
        readonly IExpandSymlinksView _expandSymlinksView;
        readonly IReportErrorsOnBuildView _reportErrorsOnBuildView;
        readonly IShowLinkCursorView _showLinkCursorView;
        readonly IEnableSwapAssetsView _enableSwapAssetsView;

        public PackageSettingsPresenter(
            IUserSettingsStorage userSettingsStorage,
            IProjectSettingsStorage projectSettingsStorage,
            IPreferencesStorage preferencesStorage,
            ISettingsRootView settingsRootView,
            ISettingsTitleView settingsTitleView,
            IShowBannerView showBannerView,
            IAlignContentView alignContentView,
            IShowExtensionsFieldView showExtensionsFieldView,
            IShowExtensionsView showExtensionsView,
            IShowAbsolutePathView showAbsolutePathView,
            IShowRelativePathView showRelativePathView,
            IShowAssetPathView showAssetPathView,
            IShowAssetView showAssetView,
            IShowPackagePathView showPackagePathView,
            IShowRuntimePathView showRuntimePathView,
            IShowLongScenePathView showLongScenePathView,
            IShowShortScenePathView showShortScenePathView,
            IShowSceneNameView showSceneNameView,
            IShowBuildIndexView showBuildIndexView,
            IShowSceneButtonsView showSceneButtonsView,
            IShowDimensionsView showDimensionsView,
            IShowBitsView showBitsView,
            IShowByteOrderView showByteOrderView,
            IShowFlipView showFlipView,
            IEnablePathValidationView enablePathValidationView,
            IExpandTildeUnixView expandTildeUnixView,
            IExpandTildeWindowsView expandTildeWindowsView,
            IExpandEnvironmentVariablesView expandEnvironmentVariablesView,
            IExpandSymlinksView expandSymlinksView,
            IReportErrorsOnBuildView reportErrorsOnBuildView,
            IShowLinkCursorView showLinkCursorView,
            IEnableSwapAssetsView enableSwapAssetsView) {
            _userSettingsStorage = userSettingsStorage;
            _projectSettingsStorage = projectSettingsStorage;
            _preferencesStorage = preferencesStorage;
            _settingsRootView = settingsRootView;
            _settingsTitleView = settingsTitleView;
            _showBannerView = showBannerView;
            _alignContentView = alignContentView;
            _showExtensionsFieldView = showExtensionsFieldView;
            _showExtensionsView = showExtensionsView;
            _showAbsolutePathView = showAbsolutePathView;
            _showRelativePathView = showRelativePathView;
            _showAssetPathView = showAssetPathView;
            _showAssetView = showAssetView;
            _showPackagePathView = showPackagePathView;
            _showRuntimePathView = showRuntimePathView;
            _showLongScenePathView = showLongScenePathView;
            _showShortScenePathView = showShortScenePathView;
            _showSceneNameView = showSceneNameView;
            _showBuildIndexView = showBuildIndexView;
            _showSceneButtonsView = showSceneButtonsView;
            _showDimensionsView = showDimensionsView;
            _showBitsView = showBitsView;
            _showByteOrderView = showByteOrderView;
            _showFlipView = showFlipView;
            _enablePathValidationView = enablePathValidationView;
            _expandTildeUnixView = expandTildeUnixView;
            _expandTildeWindowsView = expandTildeWindowsView;
            _expandEnvironmentVariablesView = expandEnvironmentVariablesView;
            _expandSymlinksView = expandSymlinksView;
            _reportErrorsOnBuildView = reportErrorsOnBuildView;
            _showLinkCursorView = showLinkCursorView;
            _enableSwapAssetsView = enableSwapAssetsView;
        }

        public void Bind() {
            UnbindAll();
            BindUserSettings();
            BindProjectSetting();
            BindPreferences();
        }

        void BindUserSettings() {
            var serializedObject = _userSettingsStorage.SerializedObject;

            _showBannerView.Bind(serializedObject, ShowBannerPropertyName);

            _alignContentView.Bind(serializedObject, AlignContentPropertyName);

            _showExtensionsFieldView.Bind(serializedObject, ShowExtensionsFieldPropertyName);
            _showExtensionsView.Bind(serializedObject, ShowExtensionsPropertyName);

            _showAbsolutePathView.Bind(serializedObject, ShowAbsolutePathPropertyName);
            _showRelativePathView.Bind(serializedObject, ShowRelativePathPropertyName);
            _showAssetPathView.Bind(serializedObject, ShowAssetPathPropertyName);
            _showAssetView.Bind(serializedObject, ShowAssetPropertyName);
            _showPackagePathView.Bind(serializedObject, ShowPackagePathPropertyName);
            _showRuntimePathView.Bind(serializedObject, ShowRuntimePathPropertyName);

            _showLongScenePathView.Bind(serializedObject, ShowLongScenePathPropertyName);
            _showShortScenePathView.Bind(serializedObject, ShowShortScenePathPropertyName);
            _showSceneNameView.Bind(serializedObject, ShowSceneNamePropertyName);
            _showBuildIndexView.Bind(serializedObject, ShowBuildIndexPropertyName);
            _showSceneButtonsView.Bind(serializedObject, ShowSceneButtonsPropertyName);

            _showDimensionsView.Bind(serializedObject, ShowDimensionsPropertyName);
            _showBitsView.Bind(serializedObject, ShowBitsPropertyName);
            _showByteOrderView.Bind(serializedObject, ShowByteOrderPropertyName);
            _showFlipView.Bind(serializedObject, ShowFlipPropertyName);

            _enablePathValidationView.Bind(serializedObject, EnablePathValidationPropertyName);

            _settingsTitleView.SetAndTrack(serializedObject, ShowBannerPropertyName);
            _settingsRootView.Track(serializedObject, OnUserSettingsChanged);
        }

        void OnUserSettingsChanged(SerializedObject serializedObject) => _userSettingsStorage.Save();

        void BindProjectSetting() {
            var serializedObject = _projectSettingsStorage.SerializedObject;

            _expandTildeUnixView.Bind(serializedObject, ExpandTildeUnixPropertyName);
            _expandTildeWindowsView.Bind(serializedObject, ExpandTildeWindowsPropertyName);
            _expandEnvironmentVariablesView.Bind(serializedObject, ExpandEnvironmentVariablesPropertyName);
            _expandSymlinksView.Bind(serializedObject, ExpandSymlinksPropertyName);

            _reportErrorsOnBuildView.Bind(serializedObject, ReportErrorsOnBuildPropertyName);

            _settingsRootView.Track(serializedObject, OnProjectSettingsChanged);
        }

        void OnProjectSettingsChanged(SerializedObject serializedObject) => _projectSettingsStorage.Save();

        void BindPreferences() {
            var serializedObject = _preferencesStorage.SerializedObject;

            _enableSwapAssetsView.Bind(serializedObject, EnableSwapAssetsPropertyName);

            _showLinkCursorView.Bind(serializedObject, ShowLinkCursorPropertyName);

            _settingsRootView.Track(serializedObject, OnPreferencesChanged);
        }

        void OnPreferencesChanged(SerializedObject serializedObject) => _preferencesStorage.Save();

        public void Dispose() => UnbindAll();
        void UnbindAll() => _settingsRootView.UnbindAll();
    }
}
