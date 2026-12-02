using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IUserSettingsLocalInstaller : ILocalInstaller { }

    internal partial class UserSettingsLocalInstaller : IUserSettingsLocalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var global = DiContainer.Global;

            global.RegisterSingle<IUserSettingsLocalInstaller, UserSettingsLocalInstaller>();

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: UserSettingsTitleLabel,
                instanceId: UserSettingsTitleKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowBannerLabel,
                instanceId: ShowBannerKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: AlignContentLabel,
                instanceId: AlignContentKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowExtensionsFieldLabel,
                instanceId: ShowExtensionsFieldKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowExtensionsLabel,
                instanceId: ShowExtensionsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowAbsolutePathLabel,
                instanceId: ShowAbsolutePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowRelativePathLabel,
                instanceId: ShowRelativePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowAssetPathLabel,
                instanceId: ShowAssetPathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowAssetLabel,
                instanceId: ShowAssetKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowPackagePathLabel,
                instanceId: ShowPackagePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowRuntimePathLabel,
                instanceId: ShowRuntimePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowLongScenePathLabel,
                instanceId: ShowLongScenePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowShortScenePathLabel,
                instanceId: ShowShortScenePathKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowSceneNameLabel,
                instanceId: ShowSceneNameKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowBuildIndexLabel,
                instanceId: ShowBuildIndexKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowSceneButtonsLabel,
                instanceId: ShowSceneButtonsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowDimensionsLabel,
                instanceId: ShowDimensionsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowBitsLabel,
                instanceId: ShowBitsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowByteOrderLabel,
                instanceId: ShowByteOrderKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowFlipLabel,
                instanceId: ShowFlipKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: EnablePathValidationLabel,
                instanceId: EnablePathValidationKeywordId,
                collectionId: KeywordsCollectionId);
        }

        public void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            container.RegisterSingleInCollectionWithId<SettingView, UserSettingsTitleView>(UserSettingsCollectionId);

            container.RegisterSingle<IShowBannerView, ShowBannerView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowBannerView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IAlignContentView, AlignContentView>();
            container.RegisterSingleInCollectionWithId<SettingView, AlignContentView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IShowExtensionsFieldView, ShowExtensionsFieldView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowExtensionsFieldView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowExtensionsView, ShowExtensionsView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowExtensionsView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IShowAbsolutePathView, ShowAbsolutePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowAbsolutePathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowRelativePathView, ShowRelativePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowRelativePathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowAssetPathView, ShowAssetPathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowAssetPathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowAssetView, ShowAssetView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowAssetView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowPackagePathView, ShowPackagePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowPackagePathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowRuntimePathView, ShowRuntimePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowRuntimePathView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IShowLongScenePathView, ShowLongScenePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowLongScenePathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowShortScenePathView, ShowShortScenePathView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowShortScenePathView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowSceneNameView, ShowSceneNameView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowSceneNameView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowBuildIndexView, ShowBuildIndexView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowBuildIndexView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowSceneButtonsView, ShowSceneButtonsView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowSceneButtonsView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IShowDimensionsView, ShowDimensionsView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowDimensionsView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowBitsView, ShowBitsView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowBitsView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowByteOrderView, ShowByteOrderView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowByteOrderView>(UserSettingsCollectionId);
            container.RegisterSingle<IShowFlipView, ShowFlipView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowFlipView>(UserSettingsCollectionId);
            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(UserSettingsCollectionId);

            container.RegisterSingle<IEnablePathValidationView, EnablePathValidationView>();
            container.RegisterSingleInCollectionWithId<SettingView, EnablePathValidationView>(UserSettingsCollectionId);
        }
    }
}