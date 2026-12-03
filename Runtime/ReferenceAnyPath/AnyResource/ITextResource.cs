using System.Threading;
using JetBrains.Annotations;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#else
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    public interface ITextResource : IResourceFile {
        /// Reads all text from the text resource asset.
        [NotNull] string ReadAllText();

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        /// Reads all text from the text resource asset asynchronously.
        [NotNull] UniTask<string> ReadAllTextAsync();

        /// Reads all text from the text resource asset asynchronously.
        [NotNull] UniTask<string> ReadAllTextAsync(CancellationToken cancellationToken);
#else
        /// Reads all text from the text resource asset asynchronously.
        [NotNull] Awaitable<string> ReadAllTextAsync();

        /// Reads all text from the text resource asset asynchronously.
        [NotNull] Awaitable<string> ReadAllTextAsync(CancellationToken cancellationToken);
#endif
    }
}