using Unity.Scripting.LifecycleManagement;
using UnityEditor;

namespace ReferenceAnyPath {
    internal interface ICoreLocalInstaller : ILocalInstaller { }

    internal partial class CoreLocalInstaller : ICoreLocalInstaller {
        [OnCodeLoaded]
        static void Register() {
            var global = DiContainer.Global;

            global.RegisterSingle<ICoreLocalInstaller, CoreLocalInstaller>();
        }

        public void Register(DiContainer container, int pathTraits = 0, SerializedProperty property = null) =>
            container.RegisterTransient<IVerticalSpaceView, VerticalSpaceView>();
    }
}