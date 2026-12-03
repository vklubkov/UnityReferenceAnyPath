using JetBrains.Annotations;

namespace ReferenceAnyPath {
    public interface IRuntimeAsset : IAsset {
        /// Returns the path for runtime use.
        [CanBeNull] string Path { get; }

#if UNITY_EDITOR
        [CanBeNull] string RuntimePath { get; }
        [CanBeNull] string RuntimePathIfExists { get; }
#endif
    }
}