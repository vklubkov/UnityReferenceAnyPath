using System;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#endif

namespace ReferenceAnyPath {
    public static class ResourceExtensions {
        [NotNull] public static byte[] ReadAllBytesFromBinaryResource(this string unpackedResourcePath) {
            var textAsset = Resources.Load<TextAsset>(unpackedResourcePath);
            return textAsset == null ? Array.Empty<byte>() : textAsset.bytes;
        }

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK

        [NotNull] public static async UniTask<byte[]> ReadAllBytesFromBinaryResourceAsync(
            this string unpackedResourcePath, CancellationToken cancellationToken) {
            var asyncOperation = Resources.LoadAsync<TextAsset>(unpackedResourcePath);
            if (asyncOperation == null)
                return Array.Empty<byte>();

            await asyncOperation.ToUniTask(cancellationToken: cancellationToken);
            var textAsset = asyncOperation.asset as TextAsset;
            return textAsset == null ? Array.Empty<byte>() : textAsset.bytes;
        }

#else

        [NotNull] public static async Awaitable<byte[]> ReadAllBytesFromBinaryResourceAsync(
            this string unpackedResourcePath, CancellationToken cancellationToken) {
            var asyncOperation = Resources.LoadAsync<TextAsset>(unpackedResourcePath);
            if (asyncOperation == null)
                return Array.Empty<byte>();

            await Awaitable.FromAsyncOperation(asyncOperation, cancellationToken);
            var textAsset = asyncOperation.asset as TextAsset;
            return textAsset == null ? Array.Empty<byte>() : textAsset.bytes;
        }

#endif

        [NotNull] public static string ReadAllTextFromTextResource(this string unpackedResourcePath) {
            var textAsset = Resources.Load<TextAsset>(unpackedResourcePath);
            return textAsset == null ? "" : textAsset.text;
        }

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK

        [NotNull] public static async UniTask<string> ReadAllTextFromTextResourceAsync(
            this string unpackedResourcePath, CancellationToken cancellationToken) {
            var asyncOperation = Resources.LoadAsync<TextAsset>(unpackedResourcePath);
            if (asyncOperation == null)
                return "";

            await asyncOperation.ToUniTask(cancellationToken: cancellationToken);
            var textAsset = asyncOperation.asset as TextAsset;
            return textAsset == null ? "" : textAsset.text;
        }

#else

        [NotNull] public static async Awaitable<string> ReadAllTextFromTextResourceAsync(
            this string unpackedResourcePath, CancellationToken cancellationToken) {
            var asyncOperation = Resources.LoadAsync<TextAsset>(unpackedResourcePath);
            if (asyncOperation == null)
                return "";

            await Awaitable.FromAsyncOperation(asyncOperation, cancellationToken);
            var textAsset = asyncOperation.asset as TextAsset;
            return textAsset == null ? "" : textAsset.text;
        }

#endif
    }
}