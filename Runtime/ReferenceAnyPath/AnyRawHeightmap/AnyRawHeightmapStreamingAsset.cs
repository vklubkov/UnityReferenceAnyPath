using System;
using System.Threading;
using UnityEngine;

#if UNITY_EDITOR
using UnityObject = UnityEngine.Object;
#endif

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
using Cysharp.Threading.Tasks;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyRawHeightmapStreamingAsset : IAnyRawHeightmapStreamingAsset {
#if UNITY_EDITOR
        public const int Traits = PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.StreamingAsset |
                                  PathTraits.Raw |
                                  PathTraits.Binary;
#endif

#pragma warning disable CS0414
        [SerializeField] string _runtimePath;
        [SerializeField] uint _x;
        [SerializeField] uint _y;
        [SerializeField] uint _bits;
        [SerializeField] ByteOrder _byteOrder;
        [SerializeField] Flip _flip;

#if UNITY_EDITOR
        [SerializeField] string _extensions = "raw, r8, r16, r32, bytes";
        [SerializeField] UnityObject _asset;
#endif
#pragma warning restore CS0414

#if !UNITY_EDITOR
        string _unpackedRuntimePath;
        bool _isRuntimePathUnpacked;

        string _streamingAssetsPath;
#endif

#if UNITY_EDITOR
        public string Path => RuntimePath;
        public string StreamingAssetsPath => Path.GetStreamingAssetsPath();
#else
        public string Path {
            get {
                if (_isRuntimePathUnpacked)
                    return _unpackedRuntimePath;

                _unpackedRuntimePath = _runtimePath.UnpackSerialized(allowEmpty: true);
                _isRuntimePathUnpacked = true;
                return _unpackedRuntimePath;
            }
        }

        public string StreamingAssetPath => _streamingAssetsPath ??= Path.GetStreamingAssetsPath();
#endif

        public uint X => _x;
        public uint Y => _y;
        public uint Bits => _bits;
        public ByteOrder ByteOrder => _byteOrder;
        public Flip Flip => _flip;

#if UNITY_EDITOR
        public string AbsolutePath => _asset.GetAbsolutePath();
        public string RelativePath => _asset.GetRelativePath();
        public string AssetPath => _asset.GetAssetPath();
        public string PackagePath => _asset.GetPackagePath();
        public string RuntimePath => _runtimePath.UnpackSerialized(allowEmpty: true);

        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);
        public string RuntimePathIfExists => _asset.GetPath(Traits, RuntimePath);

        public uint? XIfExists => _asset.GetValue(Traits, X);
        public uint? YIfExists => _asset.GetValue(Traits, Y);
        public uint? BitsIfExists => _asset.GetValue(Traits, Bits);
        public ByteOrder? ByteOrderIfExists => _asset.GetValue(Traits, ByteOrder);
        public Flip? FlipIfExists => _asset.GetValue(Traits, Flip);
#endif

#if HAS_UNITASK_PACKAGE && REFERENCE_ANY_PATH_FORCE_UNITASK
        public UniTask<byte[]> ReadAllBytesAsync() => ReadAllBytesAsync(CancellationToken.None);

        public UniTask<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken) =>
            StreamingAssetPath.ReadAllBytesFromStreamingAssetAsync(cancellationToken);
#else
        public Awaitable<byte[]> ReadAllBytesAsync() => ReadAllBytesAsync(CancellationToken.None);

        public Awaitable<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken) =>
            StreamingAssetsPath.ReadAllBytesFromStreamingAssetAsync(cancellationToken);
#endif
    }
}
