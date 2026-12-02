using FluentUI;
using UnityEditor;
using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal interface ISettingsTitleView {
        void SetAndTrack(SerializedObject serializedObject, string bindingPath);
    }

    internal class SettingsTitleView : VisualElement, ISettingsTitleView {
        readonly string _displayName;
        readonly ISettingsTitleBannerViewFactory _bannerViewFactory;
        readonly ISettingsTitleLabelViewFactory _labelViewFactory;

        VisualElement _label;
        VisualElement _image;

        public SettingsTitleView(
            ISettingsTitleBannerViewFactory bannerViewFactory,
            ISettingsTitleLabelViewFactory labelViewFactory,
            string displayName) {
            _bannerViewFactory = bannerViewFactory;
            _labelViewFactory = labelViewFactory;
            _displayName = displayName;
        }

        public void SetAndTrack(SerializedObject serializedObject, string bindingPath) {
            var property = serializedObject.FindProperty(bindingPath);
            OnShowBanner(property);
            this.WithTrackPropertyValue(property, OnShowBanner);
        }

        void OnShowBanner(SerializedProperty showBannerProperty) {
            var showBanner = showBannerProperty.boolValue;
            if (showBanner && _image == null)
                ToggleTitle(showBanner: true, elementToRemove: ref _label, elementToCreate: out _image);
            else if (!showBanner && _label == null)
                ToggleTitle(showBanner: false, elementToRemove: ref _image, elementToCreate: out _label);
        }

        void ToggleTitle(bool showBanner, ref VisualElement elementToRemove, out VisualElement elementToCreate) {
            if (elementToRemove != null) {
                Remove(elementToRemove);
                elementToRemove = null;
            }

            elementToCreate = showBanner ? _bannerViewFactory.Create() : _labelViewFactory.Create(_displayName);
            Insert(0, elementToCreate);
        }
    }
}