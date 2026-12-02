using System;
using JetBrains.Annotations;

namespace ReferenceAnyPath {
    internal partial class DiContainer {
        readonly struct Key : IEquatable<Key> {
            [NotNull] public Type Type { get; }
            [CanBeNull] public object Id { get; }

            public Key([NotNull] Type type, [CanBeNull] object id) {
                Type = type;
                Id = id;
            }

            public bool Equals(Key other) => Type == other.Type && Equals(Id, other.Id);
            public override bool Equals(object obj) => obj is Key other && Equals(other);
            public override int GetHashCode() => Id == null ? Type.GetHashCode() : HashCode.Combine(Type, Id);
            public static bool operator ==(Key left, Key right) => left.Equals(right);
            public static bool operator !=(Key left, Key right) => !left.Equals(right);
            public override string ToString() => $"({Type.Name},{Id})";
        }
    }
}