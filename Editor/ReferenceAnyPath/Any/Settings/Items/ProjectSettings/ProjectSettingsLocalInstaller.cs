using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal interface IProjectSettingsLocalInstaller : ILocalInstaller { }

    internal partial class ProjectSettingsLocalInstaller : IProjectSettingsLocalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var global = DiContainer.Global;

            global.RegisterSingle<IProjectSettingsLocalInstaller, ProjectSettingsLocalInstaller>();

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ProjectSettingsTitleLabel,
                instanceId: ProjectSettingsTitleKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ExpandTildeUnixLabel,
                instanceId: ExpandTildeUnixKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ExpandTildeWindowsLabel,
                instanceId: ExpandTildeWindowsKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ExpandEnvironmentVariablesLabel,
                instanceId: ExpandEnvironmentVariablesKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ExpandSymlinksLabel,
                instanceId: ExpandSymlinksKeywordId,
                collectionId: KeywordsCollectionId);

            global.RegisterInstanceWithIdInCollectionWithId<string, string>(
                instance: ReportErrorsOnBuildLabel,
                instanceId: ReportErrorsOnBuildKeywordId,
                collectionId: KeywordsCollectionId);
        }

        public void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            container.RegisterSingleInCollectionWithId<SettingView, ProjectSettingsTitleView>(
                ProjectSettingsCollectionId);

            container.RegisterSingle<IExpandTildeUnixView, ExpandTildeUnixView>();
            container.RegisterSingleInCollectionWithId<SettingView, ExpandTildeUnixView>(
                ProjectSettingsCollectionId);

            container.RegisterSingle<IExpandTildeWindowsView, ExpandTildeWindowsView>();
            container.RegisterSingleInCollectionWithId<SettingView, ExpandTildeWindowsView>(
                ProjectSettingsCollectionId);

            container.RegisterSingle<IExpandEnvironmentVariablesView, ExpandEnvironmentVariablesView>();
            container.RegisterSingleInCollectionWithId<SettingView, ExpandEnvironmentVariablesView>(
                ProjectSettingsCollectionId);

            container.RegisterSingle<IExpandSymlinksView, ExpandSymlinksView>();
            container.RegisterSingleInCollectionWithId<SettingView, ExpandSymlinksView>(
                ProjectSettingsCollectionId);

            container.RegisterTransientInCollectionWithId<SettingView, VerticalSpaceView>(
                ProjectSettingsCollectionId);

            container.RegisterSingle<IReportErrorsOnBuildView, ReportErrorsOnBuildView>();
            container.RegisterSingleInCollectionWithId<SettingView, ReportErrorsOnBuildView>(
                ProjectSettingsCollectionId);
        }
    }
}