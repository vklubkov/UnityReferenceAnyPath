#if UNITY_EDITOR

using System.Runtime.CompilerServices;

namespace ReferenceAnyPath {
    public static class IntFlag {
        public const int None = 0;
        public const int Bit0 = 1 << 0;
        public const int Bit1 = 1 << 1;
        public const int Bit2 = 1 << 2;
        public const int Bit3 = 1 << 3;
        public const int Bit4 = 1 << 4;
        public const int Bit5 = 1 << 5;
        public const int Bit6 = 1 << 6;
        public const int Bit7 = 1 << 7;
        public const int Bit8 = 1 << 8;
        public const int Bit9 = 1 << 9;
        public const int Bit10 = 1 << 10;
        public const int Bit11 = 1 << 11;
        public const int Bit12 = 1 << 12;
        public const int Bit13 = 1 << 13;
        public const int Bit14 = 1 << 14;
        public const int Bit15 = 1 << 15;
        public const int Bit16 = 1 << 16;
        public const int Bit17 = 1 << 17;
        public const int Bit18 = 1 << 18;
        public const int Bit19 = 1 << 19;
        public const int Bit20 = 1 << 20;
        public const int Bit21 = 1 << 21;
        public const int Bit22 = 1 << 22;
        public const int Bit23 = 1 << 23;
        public const int Bit24 = 1 << 24;
        public const int Bit25 = 1 << 25;
        public const int Bit26 = 1 << 26;
        public const int Bit27 = 1 << 27;
        public const int Bit28 = 1 << 28;
        public const int Bit29 = 1 << 29;
        public const int Bit30 = 1 << 30;
        public const int Bit31 = 1 << 31;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Has(this int target, int flags) => (target & flags) == flags;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasNo(this int target, int flags) => (target & flags) == 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyOf(this int target, int flags) => (target & flags) != 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Add(this ref int target, int flags) => target |= flags;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddIf(this ref int target, int flags, bool condition) {
            if (condition)
                target |= flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddIfAllOf(this ref int target, int targetFlags, int condition, int conditionFlags) {
            if (condition.Has(conditionFlags))
                target |= targetFlags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddIfAnyOf(this ref int target, int flags, int condition, int conditionFlags) {
            if (condition.HasAnyOf(conditionFlags))
                target |= flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Remove(this ref int target, int flags) => target &= ~flags;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveIf(this ref int target, int flags, bool condition) {
            if (condition)
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveIfAllOf(this ref int target, int flags, int condition, int conditionFlags) {
            if (condition.Has(conditionFlags))
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveIfAnyOf(this ref int target, int flags, int condition, int conditionFlags) {
            if (condition.HasAnyOf(conditionFlags))
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetIf(this ref int target, int flags, bool condition) {
            if (condition)
                target |= flags;
            else
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetIfAllOf(this ref int target, int flags, int condition, int conditionFlags) {
            if (condition.Has(conditionFlags))
                target |= flags;
            else
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetIfAnyOf(this ref int target, int flags, int condition, int conditionFlags) {
            if (condition.HasAnyOf(conditionFlags))
                target |= flags;
            else
                target &= ~flags;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ToBitIndex(this int flag) => flag switch {
            Bit0 => 0, Bit1 => 1, Bit2 => 2, Bit3 => 3, Bit4 => 4, Bit5 => 5, Bit6 => 6, Bit7 => 7,
            Bit8 => 8, Bit9 => 9, Bit10 => 10, Bit11 => 11, Bit12 => 12, Bit13 => 13, Bit14 => 14, Bit15 => 15,
            Bit16 => 16, Bit17 => 17, Bit18 => 18, Bit19 => 19, Bit20 => 20, Bit21 => 21, Bit22 => 22, Bit23 => 23,
            Bit24 => 24, Bit25 => 25, Bit26 => 26, Bit27 => 27, Bit28 => 28, Bit29 => 29, Bit30 => 30, Bit31 => 31,
            _ => -1
        };
    }
}

#endif