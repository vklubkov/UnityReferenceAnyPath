using FluentUI;

namespace ReferenceAnyPath {
    internal interface IVerticalSpaceView : ISettingView { }

    internal class VerticalSpaceView : SettingView, IVerticalSpaceView {
        public VerticalSpaceView(float space = 6f) => this
            .WithMargin(0)
            .WithPadding(0)
            .WithHeight(space);
    }
}