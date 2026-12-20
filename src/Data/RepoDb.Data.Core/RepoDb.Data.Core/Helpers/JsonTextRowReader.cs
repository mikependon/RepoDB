#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Reads the rows of a JSON file with every value as its text.
    /// </summary>
    internal sealed class JsonTextRowReader : IImportRowReader
    {
        #region Private Variables

        private readonly JsonRowReader _reader;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="JsonTextRowReader"/> and opens the file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        public JsonTextRowReader(string filename)
        {
            _reader = new JsonRowReader(filename);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Reads the next row.
        /// </summary>
        /// <param name="index">The position of each column by its name.</param>
        /// <param name="width">The number of columns.</param>
        /// <returns>The values, or <c>null</c> if there is no other row.</returns>
        public object[] Next(IDictionary<string, int> index,
            int width)
        {
            using (var row = _reader.Next())
            {
                return row == null ? null : GetValues(row,
                    index,
                    width);
            }
        }

        /// <summary>
        /// Reads the next row in an asynchronous way.
        /// </summary>
        /// <param name="index">The position of each column by its name.</param>
        /// <param name="width">The number of columns.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The values, or <c>null</c> if there is no other row.</returns>
        public async Task<object[]> NextAsync(IDictionary<string, int> index,
            int width,
            CancellationToken cancellationToken)
        {
            using (var row = await _reader.NextAsync(cancellationToken).ConfigureAwait(false))
            {
                return row == null ? null : GetValues(row,
                    index,
                    width);
            }
        }

        /// <summary>
        /// Closes the file.
        /// </summary>
        public void Dispose() =>
            _reader.Dispose();

        #endregion

        #region Properties

        /// <summary>
        /// Gets the number of the row that was read last.
        /// </summary>
        public long RowNumber => _reader.RowNumber;

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the text of a value: a typed value (<c>{ "type": ..., "value": ... }</c>) gives its value.
        /// </summary>
        /// <param name="cell">The JSON value.</param>
        /// <returns>The text, or <c>null</c>.</returns>
        private static string GetText(JsonElement cell)
        {
            if (IsTypedValue(cell))
            {
                cell = cell.GetProperty("value");
            }

            switch (cell.ValueKind)
            {
                case JsonValueKind.String:
                    return cell.GetString();
                case JsonValueKind.Null:
                    return null;
                default:
                    return cell.GetRawText();
            }
        }

        /// <summary>
        /// Checks whether a value has exactly the two properties <c>type</c> and <c>value</c>.
        /// </summary>
        /// <param name="cell">The JSON value.</param>
        /// <returns><c>true</c> if it is a typed value.</returns>
        private static bool IsTypedValue(JsonElement cell) =>
            cell.ValueKind == JsonValueKind.Object
                && cell.EnumerateObject()
                    .Count() == 2
                && cell.TryGetProperty("type",
                    out _)
                && cell.TryGetProperty("value",
                    out _);

        /// <summary>
        /// Gets the values of a row by the position of the columns.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <param name="index">The position of each column by its name.</param>
        /// <param name="width">The number of columns.</param>
        /// <returns>The values.</returns>
        private static object[] GetValues(JsonDocument row,
            IDictionary<string, int> index,
            int width)
        {
            var values = new object[width];
            foreach (var property in row.RootElement.EnumerateObject())
            {
                if (index.TryGetValue(property.Name,
                    out var position))
                {
                    values[position] = GetText(property.Value);
                }
            }

            return values;
        }

        #endregion
    }
}
