using System.Threading;
using JetBrains.Annotations;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#else
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    public interface IBinaryStreamingAsset : IStreamingAssetFile {
        // Note: no synchronous ReadAllBytes provided, because Android and WebGL
        // implementations have to use UnityWebRequest, which is always asynchronous.

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        /// Reads all bytes from the binary streaming asset asynchronously.
        [NotNull] UniTask<byte[]> ReadAllBytesAsync();

        /// Reads all bytes from the binary streaming asset asynchronously.
        [NotNull] UniTask<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken);
#else
        /// Reads all bytes from the binary streaming asset asynchronously.
        [NotNull] Awaitable<byte[]> ReadAllBytesAsync();

        /// Reads all bytes from the binary streaming asset asynchronously.
        [NotNull] Awaitable<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken);
#endif
    }
}