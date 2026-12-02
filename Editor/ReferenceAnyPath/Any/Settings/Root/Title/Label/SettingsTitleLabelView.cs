using FluentUI;
using UnityEngine;
using UnityEngine.UIElements;

namespace ReferenceAnyPath {
    internal class SettingsTitleLabelView : Label {
        public SettingsTitleLabelView(string displayName) => this
            .WithText(displayName)
            .WithFontStyleAndWeight(FontStyle.Bold)
            .WithFontSize(19)
            .WithMinWidth(280)
            .WithMargin(left: 9, right: 9, top: 2, bottom: 0);
    }
}