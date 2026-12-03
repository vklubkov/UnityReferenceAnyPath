using JetBrains.Annotations;

namespace ReferenceAnyPath {
    public interface IPath {
#if UNITY_EDITOR
        [CanBeNull] string AbsolutePath { get; }
        [CanBeNull] string RelativePath { get; }
        [CanBeNull] string AssetPath { get; }
        [CanBeNull] string PackagePath { get; }

        [CanBeNull] string AbsolutePathIfExists { get; }
        [CanBeNull] string RelativePathIfExists { get; }
        [CanBeNull] string AssetPathIfExists { get; }
        [CanBeNull] string PackagePathIfExists { get; }
#endif
    }
}