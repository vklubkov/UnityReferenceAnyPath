using System.Threading;
using JetBrains.Annotations;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#else
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    public interface ITextStreamingAsset : IStreamingAssetFile {
        // Note: no synchronous ReadAllTextAsync provided, because Android and WebGL
        // implementations have to use UnityWebRequest, which is always asynchronous.

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        /// Reads all bytes from the text streaming asset asynchronously.
        [NotNull] UniTask<string> ReadAllTextAsync();

        /// Reads all bytes from the text streaming asset asynchronously.
        [NotNull] UniTask<string> ReadAllTextAsync(CancellationToken cancellationToken);
#else
        /// Reads all bytes from the text streaming asset asynchronously.
        [NotNull] Awaitable<string> ReadAllTextAsync();

        /// Reads all bytes from the text streaming asset asynchronously.
        [NotNull] Awaitable<string> ReadAllTextAsync(CancellationToken cancellationToken);
#endif
    }
}