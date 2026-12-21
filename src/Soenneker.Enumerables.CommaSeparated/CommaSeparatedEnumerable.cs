using System;
using System.Runtime.CompilerServices;

namespace Soenneker.Enumerables.CommaSeparated;

/// <summary>
/// Allocation-free enumeration of comma-separated values using <c>ReadOnlySpan&lt;char&gt;</c>.
/// Tokens are trimmed and empty entries are skipped.
/// Intended for lightweight CSV-style inputs (no quoting/escaping).
/// </summary>
public readonly ref struct CommaSeparatedEnumerable
{
    private readonly ReadOnlySpan<char> _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CommaSeparatedEnumerable(ReadOnlySpan<char> value) => _value = value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CommaSeparatedEnumerable(string? value) => _value = value.AsSpan();

    /// <summary>
    /// Gets enumerator.
    /// </summary>
    /// <returns>The requested comma Separated Enumerator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CommaSeparatedEnumerator GetEnumerator() => new(_value);

    /// <summary>
    /// Counts non-empty, trimmed comma-separated tokens without allocations.
    /// </summary>
    /// <returns>The resulting value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public int Count()
    {
        ReadOnlySpan<char> values = _value;
        if (!values.IsEmpty && values[0] == ',')
        {
            int first = values.IndexOfAnyExcept(',');
            if (first < 0)
                return 0;

            values = values[first..];
        }

        var count = 0;
        foreach (Range range in values.Split(','))
        {
            if (!values[range].IsWhiteSpace())
                count++;
        }

        return count;
    }
}
