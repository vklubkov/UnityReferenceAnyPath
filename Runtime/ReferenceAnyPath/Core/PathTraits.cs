#if UNITY_EDITOR

namespace ReferenceAnyPath {
    public static class PathTraits  {
        public const int None = IntFlag.None;
        public const int Folder = IntFlag.Bit0;
        public const int File = IntFlag.Bit1;
        public const int Asset = IntFlag.Bit2;
        public const int Resource = IntFlag.Bit3;
        public const int StreamingAsset = IntFlag.Bit4;
        public const int Scene = IntFlag.Bit5;
        public const int Raw = IntFlag.Bit6;
        public const int Binary = IntFlag.Bit7;
    }
}

#endif