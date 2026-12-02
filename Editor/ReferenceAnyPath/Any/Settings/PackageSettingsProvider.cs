using System;
using FluentUI;
using UnityEditor;
using UnityEngine.UIElements;
using static ReferenceAnyPath.PackageConstants;
using static ReferenceAnyPath.PackageSettingsConstants;
using static UnityEditor.SettingsScope;

namespace ReferenceAnyPath {
    internal class PackageSettingsProvider : SettingsProvider {
        const string _displayPath = "Project/" + DisplayName;
        const SettingsScope _displayScope = Project;

        [SettingsProvider]
        static SettingsProvider CreateSettingsProvider() => new PackageSettingsProvider();

        SettingsRootView _root;
        IPackageSettingsPresenter _presenter;

        PackageSettingsProvider() : base(_displayPath, _displayScope) { }

        public override void OnActivate(string searchContext, VisualElement rootElement) {
            if (_root != null)
                return;

            var global = DiContainer.Global;
            var local = global.CreateChildContainer();
            global.Resolve<PackageSettingsLocalInstaller>().Register(local);
            keywords = global.Resolve<string[]>(id: KeywordsCollectionId);
            _root = local.Resolve<SettingsRootView>().AddTo(rootElement);
            _presenter = local.Resolve<IPackageSettingsPresenter>();
            _presenter.Bind();

            base.OnActivate(searchContext, rootElement);
        }

        public override void OnDeactivate() {
            base.OnDeactivate();

            keywords = Array.Empty<string>();

            _presenter?.Dispose();
            _presenter = null;

            _root?.Remove();
            _root = null;
        }
    }
}