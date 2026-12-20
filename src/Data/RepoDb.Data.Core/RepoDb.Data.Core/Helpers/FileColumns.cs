#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Finds the names of the columns of a file.
    /// </summary>
    internal static class FileColumns
    {
        #region Public Methods

        /// <summary>
        /// Gets the names that are not blank and not repeated (the case is ignored).
        /// </summary>
        /// <param name="names">The names, in the order found.</param>
        /// <returns>The distinct names.</returns>
        public static IList<string> Distinct(IEnumerable<string> names)
        {
            var columns = new List<string>();
            Add(columns,
                new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                names.Where(name => !string.IsNullOrWhiteSpace(name)));
            return columns;
        }

        /// <summary>
        /// Reads the columns of the header of a CSV file, with the repeated names renamed.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <returns>The names of the columns.</returns>
        public static IList<string> ReadCsv(string filename,
            char separator)
        {
            using (var reader = new CsvRowReader(filename,
                separator,
                true))
            {
                return Distinct(reader.ReadHeader());
            }
        }

        /// <summary>
        /// Reads the columns of the header of a CSV file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The names of the columns.</returns>
        public static async Task<IList<string>> ReadCsvAsync(string filename,
            char separator,
            CancellationToken cancellationToken)
        {
            using (var reader = new CsvRowReader(filename,
                separator,
                true))
            {
                return Distinct(await reader.ReadHeaderAsync(cancellationToken).ConfigureAwait(false));
            }
        }

        /// <summary>
        /// Reads the columns of a JSON file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <returns>The names of the columns.</returns>
        public static IList<string> ReadJson(string filename,
            int? sampleRows)
        {
            var columns = new List<string>();
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = new JsonRowReader(filename))
            {
                while (IsSampling(reader.RowNumber,
                    sampleRows))
                {
                    using (var row = reader.Next())
                    {
                        if (row == null)
                        {
                            break;
                        }

                        Add(columns,
                            found,
                            GetNames(row));
                    }
                }
            }

            return columns;
        }

        /// <summary>
        /// Reads the columns of a JSON file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The names of the columns.</returns>
        public static async Task<IList<string>> ReadJsonAsync(string filename,
            int? sampleRows,
            CancellationToken cancellationToken)
        {
            var columns = new List<string>();
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = new JsonRowReader(filename))
            {
                while (IsSampling(reader.RowNumber,
                    sampleRows))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    using (var row = await reader.NextAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (row == null)
                        {
                            break;
                        }

                        Add(columns,
                            found,
                            GetNames(row));
                    }
                }
            }

            return columns;
        }

        /// <summary>
        /// Reads the columns of an XML file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <returns>The names of the columns.</returns>
        public static IList<string> ReadXml(string filename,
            int? sampleRows)
        {
            var columns = new List<string>();
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = new XmlRowReader(filename))
            {
                while (IsSampling(reader.RowNumber,
                    sampleRows))
                {
                    var cells = reader.ReadCells();
                    if (cells == null)
                    {
                        break;
                    }

                    Add(columns,
                        found,
                        cells.Select(cell => cell.Key));
                }
            }

            return columns;
        }

        /// <summary>
        /// Reads the columns of an XML file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The names of the columns.</returns>
        public static async Task<IList<string>> ReadXmlAsync(string filename,
            int? sampleRows,
            CancellationToken cancellationToken)
        {
            var columns = new List<string>();
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = new XmlRowReader(filename))
            {
                while (IsSampling(reader.RowNumber,
                    sampleRows))
                {
                    var cells = await reader.ReadCellsAsync(cancellationToken).ConfigureAwait(false);
                    if (cells == null)
                    {
                        break;
                    }

                    Add(columns,
                        found,
                        cells.Select(cell => cell.Key));
                }
            }

            return columns;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Adds the names that were not found yet.
        /// </summary>
        /// <param name="columns">The columns found so far.</param>
        /// <param name="found">The lookup of the columns.</param>
        /// <param name="names">The names of a row.</param>
        private static void Add(IList<string> columns,
            ISet<string> found,
            IEnumerable<string> names)
        {
            foreach (var name in names)
            {
                if (found.Add(name))
                {
                    columns.Add(name);
                }
            }
        }

        /// <summary>
        /// Gets the names of the properties of a row.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>The names.</returns>
        private static IEnumerable<string> GetNames(JsonDocument row)
        {
            return row.RootElement
                .EnumerateObject()
                .Select(property => property.Name);
        }

        /// <summary>
        /// Checks whether another row is to be looked at.
        /// </summary>
        /// <param name="rowNumber">The number of rows read.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <returns>Whether to read on.</returns>
        private static bool IsSampling(long rowNumber,
            int? sampleRows)
        {
            return sampleRows == null || rowNumber < sampleRows.Value;
        }

        #endregion
    }
}
