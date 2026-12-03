using System;

#if UNITY_EDITOR
using UnityEngine;
#endif

namespace ReferenceAnyPath {
    [Serializable]
    public class AnyRawHeightmap : IAnyRawHeightmap {
#if UNITY_EDITOR

        public const int Traits = PathTraits.File |
                                  PathTraits.Raw |
                                  PathTraits.Binary;

#pragma warning disable CS0414
        [SerializeField] uint _x;
        [SerializeField] uint _y;
        [SerializeField] uint _bits;
        [SerializeField] ByteOrder _byteOrder;
        [SerializeField] Flip _flip;
        [SerializeField] string _extensions = "raw, r8, r16, r32, bytes";
        [SerializeField] string _path;
#pragma warning restore CS0414

        public uint X => _x;
        public uint Y => _y;
        public uint Bits => _bits;
        public ByteOrder ByteOrder => _byteOrder;
        public Flip Flip => _flip;

        public string AbsolutePath => _path.GetAbsolutePath();
        public string RelativePath => _path.GetRelativePath();
        public string AssetPath => _path.GetAssetPath();
        public string PackagePath => _path.GetPackagePath();

        public string AbsolutePathIfExists => _path.GetAbsolutePath(Traits);
        public string RelativePathIfExists => _path.GetRelativePath(Traits);
        public string AssetPathIfExists => _path.GetAssetPath(Traits);
        public string PackagePathIfExists => _path.GetPackagePath(Traits);

        public uint? XIfExists => _path.GetValue(Traits, X);
        public uint? YIfExists => _path.GetValue(Traits, Y);
        public uint? BitsIfExists => _path.GetValue(Traits, Bits);
        public ByteOrder? ByteOrderIfExists => _path.GetValue(Traits, ByteOrder);
        public Flip? FlipIfExists => _path.GetValue(Traits, Flip);
#endif
    }
}
