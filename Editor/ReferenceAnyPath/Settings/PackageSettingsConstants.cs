namespace ReferenceAnyPath {
    internal static class PackageSettingsConstants {
        public const string UndoName = PackageConstants.DisplayName + " settings";

        public const string BannerPath = "Packages/com.vklubkov.referenceanypath/Editor Resources/Settings Banner.png";

        public const string KeywordsCollectionId = "Settings Keywords";



        // User settings.

        public const string UserSettingsCollectionId = "User Settings";


        public const string UserSettingsTitleKeywordId = "User Settings";
        public const string UserSettingsTitleLabel = "User Settings";
        public const string UserSettingsTitleTooltip =
            "Settings for the current project stored in UserSettings folder.\n\n" +
            "The UserSettings folder is usually ignored in version control, " +
            "so you can assume that these are local settings.";


        public const string ShowBannerKeywordId = "Show Banner";
        public const string ShowBannerLabel = "Show Banner";
        public const string ShowBannerTooltip = "Toggles the visibility of the banner above.";


        public const string ShowExtensionsFieldKeywordId = "Show Extensions Field";
        public const string ShowExtensionsFieldLabel = "Show Extensions Field";
        public const string ShowExtensionsFieldTooltip = "Toggles the visibility of the Extensions field.";

        public const string ShowExtensionsKeywordId = "Show Extensions";
        public const string ShowExtensionsLabel = "Show Extensions";
        public const string ShowExtensionsTooltip = "Toggles the visibility of the Extensions info.";


        public const string AlignContentKeywordId = "Align Foldout Content";
        public const string AlignContentLabel = "Align Foldout Content";
        public const string AlignContentTooltip =
            "Toggles the alignment of the foldout content.\n\nWhen on, " +
            "the content is aligned with the left side of the input field.\n\n" +
            "Otherwise, the content takes all available horizontal space.";


        public const string ShowAbsolutePathKeywordId = "Show Absolute Path";
        public const string ShowAbsolutePathLabel = "Show Absolute Path";
        public const string ShowAbsolutePathTooltip = "Toggles the visibility of the Absolute Path info.";

        public const string ShowRelativePathKeywordId = "Show Relative Path";
        public const string ShowRelativePathLabel = "Show Relative Path";
        public const string ShowRelativePathTooltip = "Toggles the visibility of the Relative Path info.";

        public const string ShowAssetPathKeywordId = "Show Asset Path";
        public const string ShowAssetPathLabel = "Show Asset Path";
        public const string ShowAssetPathTooltip = "Toggles the visibility of the Asset Path info.";

        public const string ShowAssetKeywordId = "Show Asset";
        public const string ShowAssetLabel = "Show Asset";
        public const string ShowAssetTooltip = "Toggles the visibility of the Asset field.";

        public const string ShowPackagePathKeywordId = "Show Package Path";
        public const string ShowPackagePathLabel = "Show Package Path";
        public const string ShowPackagePathTooltip = "Toggles the visibility of the Package Path info.";

        public const string ShowRuntimePathKeywordId = "Show Runtime Path";
        public const string ShowRuntimePathLabel = "Show Runtime Path";
        public const string ShowRuntimePathTooltip = "Toggles the visibility of the Runtime Path info.";


        public const string ShowLongScenePathKeywordId = "Show Long Scene Path";
        public const string ShowLongScenePathLabel = "Show Long Scene Path";
        public const string ShowLongScenePathTooltip = "Toggles the visibility of the Long Scene Path info.";

        public const string ShowShortScenePathKeywordId = "Show Short Scene Path";
        public const string ShowShortScenePathLabel = "Show Short Scene Path";
        public const string ShowShortScenePathTooltip = "Toggles the visibility of the Short Scene Path info.";

        public const string ShowSceneNameKeywordId = "Show Scene Name";
        public const string ShowSceneNameLabel = "Show Scene Name";
        public const string ShowSceneNameTooltip ="Toggles the visibility of the Scene Name info.";

        public const string ShowBuildIndexKeywordId = "Show Scene Build Index";
        public const string ShowBuildIndexLabel = "Show Scene Build Index";
        public const string ShowBuildIndexTooltip = "Toggles the visibility of the Scene Build Index info.";

        public const string ShowSceneButtonsKeywordId = "Show Scene Buttons";
        public const string ShowSceneButtonsLabel = "Show Scene Buttons";
        public const string ShowSceneButtonsTooltip = "Toggles the visibility of the Scene Buttons block.";


        public const string ShowDimensionsKeywordId = "Show Raw Heightmap Dimensions Field";
        public const string ShowDimensionsLabel = "Show Raw Heightmap Dimensions Field";
        public const string ShowDimensionsTooltip = "Toggles the visibility of the Raw Heightmap Dimensions field.";

        public const string ShowBitsKeywordId = "Show Raw Heightmap Bits Field";
        public const string ShowBitsLabel = "Show Raw Heightmap Bits Field";
        public const string ShowBitsTooltip = "Toggles the visibility of the Raw Heightmap Bits field.";

        public const string ShowByteOrderKeywordId = "Show Raw Heightmap Byte Order Field";
        public const string ShowByteOrderLabel = "Show Raw Heightmap Byte Order Field";
        public const string ShowByteOrderTooltip = "Toggles the visibility of the Raw Heightmap Byte Order field.";

        public const string ShowFlipKeywordId = "Show Raw Heightmap Flip Field";
        public const string ShowFlipLabel = "Show Raw Heightmap Flip Field";
        public const string ShowFlipTooltip = "Toggles the visibility of the Raw Heightmap Flip field.";


        public const string EnablePathValidationKeywordId = "Enable Multithreaded Path Validation";
        public const string EnablePathValidationLabel = "Enable Multithreaded Path Validation";
        public const string EnablePathValidationTooltip =
            "Toggles the validation of non-asset paths in a background thread.\n\n" +
            "When enabled, Reference Any Path polls for existence of the referenced OS paths in a thread.";


        // Project settings.

        public const string ProjectSettingsCollectionId = "Project Settings";


        public const string ProjectSettingsTitleKeywordId = "Project Settings";
        public const string ProjectSettingsTitleLabel = "Project Settings";
        public const string ProjectSettingsTitleTooltip =
            "Settings for the current project stored in ProjectSettings folder.\n\n" +
            "The ProjectSettings folder is usually added to version control, " +
            "so you can assume that these are team-shared settings.";


        public const string ExpandTildeUnixKeywordId = "Expand `~` on Linux and Mac OS";
        public const string ExpandTildeUnixLabel = "Expand `~` on Linux and Mac OS";
        public const string ExpandTildeUnixTooltip =
            "Toggles the expansion of paths starting with `~` when parsing the user input.\n\n" +
            "This is the native behaviour on Unix-based systems.\n\n" +
            "If not enabled for Windows, such paths are not portable.";

        public const string ExpandTildeWindowsKeywordId = "Expand `~` on Windows";
        public const string ExpandTildeWindowsLabel = "Expand `~` on Windows";
        public const string ExpandTildeWindowsTooltip =
            "Toggles the expansion of paths starting with `~` when parsing the user input.\n\n" +
            "This is not the native behaviour on Windows.\n\n" +
            "This option is provided to make the feature portable.";

        public const string ExpandEnvironmentVariablesKeywordId = "Expand Environment Variables";
        public const string ExpandEnvironmentVariablesLabel = "Expand Environment Variables";
        public const string ExpandEnvironmentVariablesTooltip =
            "Toggles the expansion of environment variables when parsing the user input.";

        public const string ExpandSymlinksKeywordId = "Expand Symlinks";
        public const string ExpandSymlinksLabel = "Expand Symlinks";
        public const string ExpandSymlinksTooltip =
            "Toggles the expansion of symlinks when parsing the user input.\n\n" +
            "Disabled by default because usually you don't want to expand symlinks.";


        public const string ReportErrorsOnBuildKeywordId = "Report Errors on Build";
        public const string ReportErrorsOnBuildLabel = "Report Errors on Build";
        public const string ReportErrorsOnBuildTooltip =
            "Toggles the error logging from `OnBeforeSerialize` during project builds.\n\n" +
            "Only runtime-related errors are reported, and any of them cause the build to fail.\n\n" +
            "Consider disabling this setting if:\n\n" +
            "• You want the project build to complete successfully even in case the referenced paths have errors.\n\n" +
            "• You encounter cryptic errors (e.g., \"Objects are trying to be loaded during a domain backup. ...\") " +
            "that have their roots in `OnBeforeSerialize` but do not start with [REFERENCE ANY PATH] tag.";



        // Preferences.

        public const string PreferencesCollectionId = "Preferences";


        public const string PreferencesTitleKeywordId = "Preferences";
        public const string PreferencesTitleLabel = "Preferences";
        public const string PreferencesTitleTooltip =
            "Settings for all projects under the current OS profile on this machine.\n\n" +
            "You can safely assume that these are local settings.";


        public const string ShowLinkCursorKeywordId = "Show Link Cursor";
        public const string ShowLinkCursorLabel = "Show Link Cursor";
        public const string ShowLinkCursorTooltip =
            "Toggles the presence of the Link Cursor when hovering over the links.\n\nDisabled " +
            "by default because the Link Cursor in Unity is not good enough at pointing at things.";


        public const string EnableSwapAssetsKeywordId = "Enable the `Swap Assets` Quick Fix Action";
        public const string EnableSwapAssetsLabel = "Enable the `Swap Assets` Quick Fix Action";
        public const string EnableSwapAssetsTooltip =
            "Toggles the presence of the 'Swap Assets' Quick Fix Action for invalid " +
            "asset references.\n\nDisabled by default because this action has no Undo.";
    }
}