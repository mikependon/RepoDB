#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Renames the repeated names of a CSV header.
    /// </summary>
    internal static class CsvHeader
    {
        #region Public Methods

        /// <summary>
        /// Gives every repeated name (the case is ignored) a number suffix that no other column has.
        /// </summary>
        /// <param name="header">The names of the header.</param>
        /// <returns>The unique names. A blank name is kept as it is.</returns>
        public static string[] Unique(string[] header)
        {
            var taken = new HashSet<string>(header,
                StringComparer.OrdinalIgnoreCase);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var names = new string[header.Length];
            for (var i = 0; i < header.Length; i++)
            {
                names[i] = string.IsNullOrWhiteSpace(header[i]) || seen.Add(header[i]) ? header[i] : Suffix(header[i],
                    taken);
            }

            return names;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the first suffixed name that is not taken, and takes it.
        /// </summary>
        /// <param name="name">The repeated name.</param>
        /// <param name="taken">The names that are taken.</param>
        /// <returns>The new name.</returns>
        private static string Suffix(string name,
            ISet<string> taken)
        {
            var number = 2;
            while (!taken.Add($"{name}_{number}"))
            {
                number++;
            }

            return $"{name}_{number}";
        }

        #endregion
    }
}
