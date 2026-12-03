namespace ReferenceAnyPath {
    public interface IRawHeightmapRuntime : IRawHeightmap {
#if !UNITY_EDITOR
        uint X { get; }
        uint Y { get; }
        uint Bits { get;}
        ByteOrder ByteOrder { get; }
        Flip Flip { get; }
#endif
    }
}