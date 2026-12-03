#if UNITY_EDITOR
using JetBrains.Annotations;
#endif

namespace ReferenceAnyPath {
    public interface IRawHeightmap : IFile {
#if UNITY_EDITOR
        uint X { get; }
        uint Y { get; }
        uint Bits { get;}
        ByteOrder ByteOrder { get; }
        Flip Flip { get; }

        [CanBeNull] uint? XIfExists { get; }
        [CanBeNull] uint? YIfExists { get; }
        [CanBeNull] uint? BitsIfExists { get; }
        [CanBeNull] ByteOrder? ByteOrderIfExists { get; }
        [CanBeNull] Flip? FlipIfExists { get; }
#endif
    }
}