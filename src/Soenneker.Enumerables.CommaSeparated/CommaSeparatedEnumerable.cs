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
        // With no adjacent separators or whitespace, only the ends can be empty.
        if (values.Length >= 32 && values[0] != ',' && values[..32].Contains(',') &&
            !values.ContainsAnyExceptInRange('!', '~') && values.IndexOf(",,") < 0)
            return values.Count(',') + (values[^1] == ',' ? 0 : 1);

        int count = 0;
        while (!values.IsEmpty)
        {
            if (values[0] == ',')
            {
                int next = values.IndexOfAnyExcept(',');
                if (next < 0)
                    break;
                values = values[next..];
            }

            int end = values.IndexOf(',');
            if (end < 0)
                return values.IsWhiteSpace() ? count : count + 1;

            if (!char.IsWhiteSpace(values[0]) || !values[..end].IsWhiteSpace())
                count++;

            values = values[(end + 1)..];
        }

        return count;
    }
}
