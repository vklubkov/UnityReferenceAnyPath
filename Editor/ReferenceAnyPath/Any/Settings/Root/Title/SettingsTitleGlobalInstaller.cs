using Unity.Scripting.LifecycleManagement;

namespace ReferenceAnyPath {
    internal static partial class SettingsTitleGlobalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var container = DiContainer.Global;

            container.RegisterSingle<ISettingsTitleBannerViewFactory, SettingsTitleBannerViewFactory>();
            container.RegisterSingle<ISettingsTitleLabelViewFactory, SettingsTitleLabelViewFactory>();
        }
    }
}