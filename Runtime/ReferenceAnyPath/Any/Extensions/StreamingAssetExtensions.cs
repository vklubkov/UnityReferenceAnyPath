using System.IO;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#endif

#if UNITY_ANDROID || UNITY_WEBGL
using System;
using UnityEngine.Networking;
#endif

namespace ReferenceAnyPath {
    public static class StreamingAssetExtensions {
        public static string GetStreamingAssetsPath(this string unpackedRuntimePath) {
            if (unpackedRuntimePath == null)
                return null;

            var streamingAssetsPath = Application.streamingAssetsPath;
            if (unpackedRuntimePath == string.Empty)
                return streamingAssetsPath;

            return streamingAssetsPath + '/' + unpackedRuntimePath;
        }

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        [NotNull] public static async UniTask<byte[]> ReadAllBytesFromStreamingAssetAsync(
            this  string unpackedStreamingAssetPath, CancellationToken cancellationToken) {
#if UNITY_ANDROID || UNITY_WEBGL
            using var request = UnityWebRequest.Get(unpackedStreamingAssetPath);

            var asyncOperation = request.SendWebRequest();
            await asyncOperation.ToUniTask(cancellationToken: cancellationToken);

            if (asyncOperation.webRequest.result != UnityWebRequest.Result.Success)
                return Array.Empty<byte>();

            return asyncOperation.webRequest.downloadHandler.data ?? Array.Empty<byte>();
#else
            await UniTask.SwitchToThreadPool();

            try {
                return await File.ReadAllBytesAsync(unpackedStreamingAssetPath, cancellationToken);
            }
            finally {
                await UniTask.SwitchToMainThread();
            }
#endif
        }
#else
        [NotNull] public static async Awaitable<byte[]> ReadAllBytesFromStreamingAssetAsync(
            this string unpackedStreamingAssetPath, CancellationToken cancellationToken) {
#if UNITY_ANDROID || UNITY_WEBGL
            using var request = UnityWebRequest.Get(unpackedStreamingAssetPath);

            var asyncOperation = request.SendWebRequest();
            await Awaitable.FromAsyncOperation(asyncOperation, cancellationToken);

            if (asyncOperation.webRequest.result != UnityWebRequest.Result.Success)
                return Array.Empty<byte>();

            return asyncOperation.webRequest.downloadHandler.data ?? Array.Empty<byte>();
#else
            await Awaitable.BackgroundThreadAsync();

            try {
                return await File.ReadAllBytesAsync(unpackedStreamingAssetPath, cancellationToken);
            }
            finally {
                await Awaitable.MainThreadAsync();
            }
#endif
        }
#endif

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        [NotNull] public static async UniTask<string> ReadAllTextFromStreamingAssetAsync(
            this  string unpackedStreamingAssetPath, CancellationToken cancellationToken) {
#if UNITY_ANDROID || UNITY_WEBGL
            using var request = UnityWebRequest.Get(unpackedStreamingAssetPath);

            var asyncOperation = request.SendWebRequest();
            await asyncOperation.ToUniTask(cancellationToken: cancellationToken);

            if (asyncOperation.webRequest.result != UnityWebRequest.Result.Success)
                return "";

            return asyncOperation.webRequest.downloadHandler.text ?? "";
#else
            await UniTask.SwitchToThreadPool();

            try {
                return await File.ReadAllTextAsync(unpackedStreamingAssetPath, cancellationToken);
            }
            finally {
                await UniTask.SwitchToMainThread();
            }
#endif
        }
#else
        [NotNull] public static async Awaitable<string> ReadAllTextFromStreamingAssetAsync(
            this string unpackedStreamingAssetPath, CancellationToken cancellationToken) {
#if UNITY_ANDROID || UNITY_WEBGL
            using var request = UnityWebRequest.Get(unpackedStreamingAssetPath);

            var asyncOperation = request.SendWebRequest();
            await Awaitable.FromAsyncOperation(asyncOperation, cancellationToken);

            if (asyncOperation.webRequest.result != UnityWebRequest.Result.Success)
                return "";

            return asyncOperation.webRequest.downloadHandler.text ?? "";
#else
            await Awaitable.BackgroundThreadAsync();

            try {
                return await File.ReadAllTextAsync(unpackedStreamingAssetPath, cancellationToken);
            }
            finally {
                await Awaitable.MainThreadAsync();
            }
#endif
        }
#endif
    }
}