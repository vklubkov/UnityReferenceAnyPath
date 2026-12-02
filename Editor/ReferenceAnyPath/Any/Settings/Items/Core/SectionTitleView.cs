using FluentUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal abstract class SectionTitleView : SettingView {
        protected SectionTitleView(string displayName, string tooltip) {
            New
                .Label()
                .WithText(displayName)
                .WithTooltip(tooltip)
                .WithFontStyleAndWeight(FontStyle.Bold)
                .WithFlexGrow(0)
                .WithMarginTopBottom(10, 1)
                .WithMarginLeft(13)
                .WithHeight(EditorGUIUtility.singleLineHeight)
                .AddTo(this);

            New
                .VisualElement()
                .WithFlexGrow(1)
                .AddTo(this);

            this.WithFlexDirection(FlexDirection.Row);
        }
    }
}