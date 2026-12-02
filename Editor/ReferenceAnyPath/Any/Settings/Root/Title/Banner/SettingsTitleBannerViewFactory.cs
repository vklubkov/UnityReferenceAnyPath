using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal interface ISettingsTitleBannerViewFactory {
        public VisualElement Create();
    }

    internal class SettingsTitleBannerViewFactory : ISettingsTitleBannerViewFactory {
        public VisualElement Create() => new SettingsTitleBannerView();
    }
}