using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IPreferencesLocalInstaller : ILocalInstaller { }

    internal partial class PreferencesLocalInstaller : IPreferencesLocalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var global = DiContainer.Global;

            global.RegisterSingle<IPreferencesLocalInstaller, PreferencesLocalInstaller>();

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: PreferencesTitleLabel,
                instanceId: PreferencesTitleKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: EnableSwapAssetsLabel,
                instanceId: EnableSwapAssetsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ShowLinkCursorLabel,
                instanceId: ShowLinkCursorKeywordId,
                collectionId: KeywordsCollectionId);
        }

        public void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            container.RegisterSingleInCollectionWithId<SettingView, PreferencesTitleView>(PreferencesCollectionId);

            container.RegisterSingle<IEnableSwapAssetsView, EnableSwapAssetsView>();
            container.RegisterSingleInCollectionWithId<SettingView, EnableSwapAssetsView>(PreferencesCollectionId);

            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(PreferencesCollectionId);

            container.RegisterSingle<IShowLinkCursorView, ShowLinkCursorView>();
            container.RegisterSingleInCollectionWithId<SettingView, ShowLinkCursorView>(PreferencesCollectionId);
        }
    }
}