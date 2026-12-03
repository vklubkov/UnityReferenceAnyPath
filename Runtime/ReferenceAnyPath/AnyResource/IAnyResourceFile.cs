using UnityObject =  UnityEngine.Object;

namespace ReferenceAnyPath {
    public interface IAnyResourceFile<T> : IResourceFile<T> where T : UnityObject { }
}