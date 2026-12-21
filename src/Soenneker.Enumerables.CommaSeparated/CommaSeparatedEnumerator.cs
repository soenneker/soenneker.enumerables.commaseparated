using System;
using System.Runtime.CompilerServices;

namespace Soenneker.Enumerables.CommaSeparated;

/// <summary>
/// Stack-only enumerator that yields trimmed comma-separated tokens without allocations.
/// </summary>
public ref struct CommaSeparatedEnumerator
{
    private ReadOnlySpan<char> _remaining;
    private ReadOnlySpan<char> _current;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CommaSeparatedEnumerator(ReadOnlySpan<char> value)
    {
        _remaining = value;
        _current = default;
    }

    /// <summary>
    /// The current token (trimmed, non-empty).
    /// </summary>
    public ReadOnlySpan<char> Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    /// <summary>
    /// Advances to the next token.
    /// </summary>
    /// <returns>true if advances to the next token; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        while (true)
        {
            if (_remaining.IsEmpty)
                return false;

            int idx = _remaining.IndexOf(',');

            if (idx < 0)
            {
                _current = _remaining.Trim();
                _remaining = default;
                return !_current.IsEmpty;
            }

            _current = _remaining[..idx]
                .Trim();
            _remaining = _remaining[(idx + 1)..];

            if (!_current.IsEmpty)
                return true;

            // Skip a run of separators in a single search after an empty token.
            if (!_remaining.IsEmpty && _remaining[0] == ',')
            {
                int next = _remaining.IndexOfAnyExcept(',');
                _remaining = next < 0 ? default : _remaining[next..];
            }
        }
    }
}
