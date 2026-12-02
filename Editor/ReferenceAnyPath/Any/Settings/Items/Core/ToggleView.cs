using FluentUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.EditorGUIUtility;
using static UnityEngine.UIElements.FlexDirection;

namespace ReferenceAnyPath {
    internal interface IToggleView {
        void Bind(SerializedObject serializedObject, string bindingPath);
    }

    internal abstract class ToggleView : SettingView {
        readonly Toggle _toggle;

        protected ToggleView(string displayName, string tooltip) {
            this
                .WithFlexDirection(Row)
                .WithFlexGrow(0)
                .WithMarginLeft(13)
                .WithMarginTopBottom(1)
                .WithMinWidth(280)
                .WithMinHeight(singleLineHeight);

            New
                .Label()
                .WithText(displayName)
                .WithTooltip(tooltip)
                .WithWidth(250)
                .AddTo(this);

            _toggle = New
                .Toggle()
                .WithoutLabel()
                .WithFlexGrow(0)
                .AddTo(this);

            New
                .VisualElement()
                .WithFlexGrow(1)
                .AddTo(this);
        }

        public void Bind(SerializedObject serializedObject, string bindingPath) =>
            _toggle.WithBindProperty(serializedObject, bindingPath);
    }
}