using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal interface ISettingsTitleLabelViewFactory {
        public VisualElement Create(string displayName);
    }

    internal class SettingsTitleLabelViewFactory : ISettingsTitleLabelViewFactory {
        public VisualElement Create(string displayName) => new SettingsTitleLabelView(displayName);
    }
}