using Soenneker.Tests.Unit;

namespace Soenneker.Enumerables.CommaSeparated.Tests;

public sealed class CommaSeparatedEnumerableTests : UnitTest
{
    [Test]
    [Arguments(",,,,", 0)]
    [Arguments(",,, a, , b,\t, ,", 2)]
    [Arguments("a,b,c", 3)]
    public void CountMatchesEnumeration(string input, int expected)
    {
        var values = new CommaSeparatedEnumerable(input);
        int count = 0;
        foreach (var value in values)
            count++;

        if (count != expected || values.Count() != count)
            throw new System.InvalidOperationException("Count and enumeration must agree on non-empty values.");
    }
}
