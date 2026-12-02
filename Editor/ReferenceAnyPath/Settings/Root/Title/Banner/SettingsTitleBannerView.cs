using FluentUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using static ReferenceAnyPath.PackageSettingsConstants;
using static UnityEditor.EditorApplication;
using static UnityEditor.EditorUtility;

namespace ReferenceAnyPath {
    internal class SettingsTitleBannerView : Image {
        VisualElement _parent;

        public SettingsTitleBannerView() => this
            .WithMinWidth(280)
            .WithMarginLeft(0)
            .WithPaddingLeft(0)
            .WithMarginBottom(5)
            .WithOnAttachToPanel(OnAttach)
            .WithOnDetachFromPanel(OnDetach);

        void OnAttach(AttachToPanelEvent evt) {
            var banner = AssetDatabase.LoadAssetAtPath<Texture2D>(BannerPath);
            if (banner == null)
                return;

            this.WithImage(banner);

            _parent = parent;

            // WORKAROUND #1 PART 1 (see Documentation~/Workarounds.md)
            PreserveImageAspectRatio(_parent);
            _parent.WithOnGeometryChanged(PreserveImageAspectRatio);
            // END WORKAROUND #1 PART 1
        }

        void OnDetach(DetachFromPanelEvent evt) {
            if (image == null)
                return;

            image = null;

            // WORKAROUND #2 (see Documentation~/Workarounds.md)
            delayCall += UnloadUnusedAssetsImmediate;
            // END WORKAROUND #2

            _parent.WithoutOnGeometryChanged(PreserveImageAspectRatio);
            _parent = null;
        }

        void PreserveImageAspectRatio(GeometryChangedEvent evt) {
            if (evt.target is not SettingsTitleView container)
                return;

            PreserveImageAspectRatio(container);
        }

        // WORKAROUND #1 PART 2 (see Documentation~/Workarounds.md)
        void PreserveImageAspectRatio(VisualElement container) {
            if (image == null) {
                this
                    .WithHeight(0)
                    .WithMinHeight(0);

                return;
            }

            var containerWidth = container.resolvedStyle.width;
            var imageMinWidth = resolvedStyle.minWidth.value;
            var targetWidth = Mathf.Max(containerWidth, imageMinWidth);
            var aspectRatio = (float)image.height / image.width;
            var newHeight = targetWidth * aspectRatio;

            this
                .WithHeight(newHeight)
                .WithMinHeight(newHeight);
        }
        // END WORKAROUND #1 PART 2
    }
}