#if UNITY_EDITOR
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
#endif

namespace ReferenceAnyPath {
    public interface IScene : IAssetFile {
#if UNITY_EDITOR
        /// Opens the Scene in Editor.
        public Scene OpenScene(OpenSceneMode mode);
#endif
    }
}