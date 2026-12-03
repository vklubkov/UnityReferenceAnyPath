using JetBrains.Annotations;

namespace ReferenceAnyPath {
    public interface IStreamingAsset : IRuntimeAsset {
        /// Returns the full path of the asset on the target file system.
        [CanBeNull] string StreamingAssetsPath { get; }
    }
}