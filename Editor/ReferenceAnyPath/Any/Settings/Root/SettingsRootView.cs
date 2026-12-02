using System;
using System.Collections.Generic;
using FluentUI;
using UnityEditor;
using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal interface ISettingsRootView {
        void Track(SerializedObject serializedObject, Action<SerializedObject> callback);
        void UnbindAll();
    }

    internal class SettingsRootView : VisualElement, ISettingsRootView {
        readonly List<VisualElement> _trackers = new();

        public SettingsRootView(SettingsTitleView titleView, SettingsScrollView scrollView) {
            Add(titleView);
            Add(scrollView);

            this.WithFlexDirection(FlexDirection.Column)
                .WithFlexGrow(1);
        }

        public void Track(SerializedObject serializedObject, Action<SerializedObject> callback) => _trackers.Add(New
            .VisualElement()
            .WithPickingMode(PickingMode.Ignore)
            .WithTrackSerializedObjectValue(serializedObject, callback)
            .AddTo(this));

        public void UnbindAll() {
            this.WithoutBind();

            foreach (var tracker in _trackers)
                tracker?.Remove();

            _trackers.Clear();
        }
    }
}