using System.Threading;
using JetBrains.Annotations;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#else
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    public interface IBinaryResource : IResourceFile {
        /// Reads all bytes from the binary resource asset.
        [NotNull] byte[] ReadAllBytes();

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        /// Reads all bytes from the binary resource asset asynchronously.
        [NotNull] UniTask<byte[]> ReadAllBytesAsync();

        /// Reads all bytes from the binary resource asset asynchronously.
        [NotNull] UniTask<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken);
#else
        /// Reads all bytes from the binary resource asset asynchronously.
        [NotNull] Awaitable<byte[]> ReadAllBytesAsync();

        /// Reads all bytes from the binary resource asset asynchronously.
        [NotNull] Awaitable<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken);
#endif
    }
}