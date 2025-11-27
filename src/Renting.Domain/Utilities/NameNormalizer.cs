using System;
using System.Buffers;

namespace Renting.Domain.Utilities
{
    /// <summary>Provides allocation-aware normalization helpers for short text fields.</summary>
    public static class NameNormalizer
    {
        /// <summary>Trims and collapses whitespace using pooled buffers.</summary>
        public static string Normalize(ReadOnlySpan<char> input)
        {
            var span = input.Trim();
            if (span.IsEmpty) return string.Empty;
            var pool = ArrayPool<char>.Shared;
            var rented = pool.Rent(span.Length);
            var w = 0;
            var prevWs = false;
            for (var i = 0; i < span.Length; i++)
            {
                var ch = span[i];
                var ws = char.IsWhiteSpace(ch);
                if (ws)
                {
                    if (prevWs) continue;
                    rented[w++] = ' ';
                    prevWs = true;
                }
                else
                {
                    rented[w++] = ch;
                    prevWs = false;
                }
            }
            var result = new string(rented, 0, w);
            pool.Return(rented);
            return result;
        }
    }
}
