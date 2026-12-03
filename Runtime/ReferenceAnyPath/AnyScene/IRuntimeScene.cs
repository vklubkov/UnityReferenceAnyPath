using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ReferenceAnyPath {
    public interface IRuntimeScene : IScene, IRuntimeFile {
        [CanBeNull] string LongPath { get; }
        [CanBeNull] string ShortPath { get; }
        [CanBeNull] string SceneName { get; }
        int BuildIndex { get; }

#if UNITY_EDITOR
        [CanBeNull] public string LongPathIfExists { get; }
        [CanBeNull] public string ShortPathIfExists { get; }
        [CanBeNull] public string NameIfExists { get; }
        [CanBeNull] public int? BuildIndexIfExists { get; }
#endif

        // Note:
        // For some reason, only one overload of SceneManager.LoadScene...() returns Scene.

        /// Loads the Scene. The loaded Scene can be obtained via SceneManager.GetScene...() methods.
        void LoadScene();

        /// Loads the Scene.
        /// The loaded Scene can be obtained via SceneManager.GetScene...() methods.
        void LoadScene(LoadSceneMode mode);

        /// Loads the Scene.
        Scene LoadScene(LoadSceneParameters parameters);

        /// Loads the Scene. The loaded Scene can be obtained via SceneManager.GetScene...() methods.
        [CanBeNull] AsyncOperation LoadSceneAsync();

        /// Loads the Scene. The loaded Scene can be obtained via SceneManager.GetScene...() methods.
        [CanBeNull] AsyncOperation LoadSceneAsync(LoadSceneMode mode);

        /// Loads the Scene. The loaded Scene can be obtained via SceneManager.GetScene...() methods.
        [CanBeNull] AsyncOperation LoadSceneAsync(LoadSceneParameters parameters);
    }
}