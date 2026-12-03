using System;

#if UNITY_EDITOR
using UnityEngine;
using UnityObject =  UnityEngine.Object;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyRawHeightmapAsset : IAnyRawHeightmapAsset {
#if UNITY_EDITOR
        public const int Traits = PathTraits.File |
                                  PathTraits.Asset |
                                  PathTraits.Raw |
                                  PathTraits.Binary;

#pragma warning disable CS0414
        // Editor
        [SerializeField] uint _x;
        [SerializeField] uint _y;
        [SerializeField] uint _bits;
        [SerializeField] ByteOrder _byteOrder;
        [SerializeField] Flip _flip;
        [SerializeField] string _extensions = "raw, r8, r16, r32, bytes";
        [SerializeField] UnityObject _asset;
#pragma warning restore CS0414

        public uint X => _x;
        public uint Y => _y;
        public uint Bits => _bits;
        public ByteOrder ByteOrder => _byteOrder;
        public Flip Flip => _flip;

        public string AbsolutePath => _asset.GetAbsolutePath();
        public string RelativePath => _asset.GetRelativePath();
        public string AssetPath => _asset.GetAssetPath();
        public string PackagePath => _asset.GetPackagePath();

        public string AbsolutePathIfExists => _asset.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _asset.GetRelativePath(Traits);
        public string AssetPathIfExists => _asset.GetAssetPath(Traits);
        public string PackagePathIfExists => _asset.GetPackagePath(Traits);

        public uint? XIfExists => _asset.GetValue(Traits, X);
        public uint? YIfExists => _asset.GetValue(Traits, Y);
        public uint? BitsIfExists => _asset.GetValue(Traits, Bits);
        public ByteOrder? ByteOrderIfExists => _asset.GetValue(Traits, ByteOrder);
        public Flip? FlipIfExists => _asset.GetValue(Traits, Flip);
#endif
    }
}
