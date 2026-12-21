using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.Spans.Readonly.Types;

/// <summary>
/// Helpful extension methods surrounding ReadOnlySpan of Type
/// </summary>
public static class ReadOnlySpanTypesExtension
{
    /// <summary>
    /// Computes an order-sensitive hash code from the runtime identity of each type in the span.
    /// </summary>
    /// <returns>A process-local, non-cryptographic hash code. Collisions are possible.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToHashKey(this System.ReadOnlySpan<System.Type> types)
    {
        int len = types.Length;

        if (len == 0)
            return 0;

        int hash = unchecked((int)2166136261 * 16777619) ^ RuntimeHelpers.GetHashCode(types[0]);

        for (var i = 1; i < len; i++)
            hash = unchecked((hash * 16777619) ^ RuntimeHelpers.GetHashCode(types[i]));

        return hash;
    }
}
