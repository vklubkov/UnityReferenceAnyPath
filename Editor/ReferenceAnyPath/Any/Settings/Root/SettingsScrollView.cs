using System.Collections.Generic;
using FluentUI;
using UnityEngine.UIElements;
using static ReferenceAnyPath.PackageSettingsConstants;

namespace ReferenceAnyPath {
    internal class SettingsScrollView : ScrollView {
        public SettingsScrollView(
            [Id(UserSettingsCollectionId)] SettingView[] userSettingsViews,
            [Id(ProjectSettingsCollectionId)] SettingView[] projectSettingsViews,
            [Id(PreferencesCollectionId)] SettingView[] preferencesViews) {
            AddSettings(userSettingsViews);
            AddSettings(projectSettingsViews);
            AddSettings(preferencesViews);

            this.WithPosition(Position.Relative)
                .WithFlexGrow(1);
        }

        void AddSettings(IEnumerable<VisualElement> settingViews) {
            foreach (var settingView in settingViews)
                Add(settingView);
        }
    }
}