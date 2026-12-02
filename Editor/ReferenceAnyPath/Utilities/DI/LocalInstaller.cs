using UnityEditor;

namespace ReferenceAnyPath {
    internal interface ILocalInstaller {
        void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null);
    }

    internal abstract class LocalInstaller : ILocalInstaller {
        readonly ILocalInstaller[] _installers;

        protected LocalInstaller(ILocalInstaller[] installers) => _installers = installers;

        public virtual void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) {
            foreach (var installer in _installers)
                installer.Register(container, pathTraits, property);
        }
    }
}