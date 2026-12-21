using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.Readonly.Types.Tests;

public sealed class ReadOnlySpanTypesExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Keys_match_the_original_ordered_recurrence()
    {
        System.Type[] types = [typeof(string), typeof(int), typeof(string)];
        int expected = unchecked((int)2166136261);
        if (ReadOnlySpanTypesExtension.ToHashKey([]) != 0)
            throw new System.InvalidOperationException();

        for (int i = 0; i < types.Length; i++)
        {
            expected = unchecked((expected * 16777619) ^ System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(types[i]));
            if (ReadOnlySpanTypesExtension.ToHashKey(types[..(i + 1)]) != expected)
                throw new System.InvalidOperationException();
        }
    }
}
