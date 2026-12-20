#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Threading;
using System.Threading.Tasks;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Creates the <see cref="FileDataReader"/> of each file format.
    /// </summary>
    internal static class FileDataReaderFactory
    {
        #region Public Methods

        /// <summary>
        /// Creates the reader of a CSV file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <returns>The reader.</returns>
        public static FileDataReader CreateCsv(string filename,
            char separator)
        {
            var reader = new CsvRowReader(filename,
                separator,
                true);
            try
            {
                return new FileDataReader(reader,
                    FileColumns.Distinct(reader.ReadHeader()));
            }
            catch
            {
                reader.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Creates the reader of a CSV file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The reader.</returns>
        public static async Task<FileDataReader> CreateCsvAsync(string filename,
            char separator,
            CancellationToken cancellationToken)
        {
            var reader = new CsvRowReader(filename,
                separator,
                true);
            try
            {
                var header = await reader.ReadHeaderAsync(cancellationToken).ConfigureAwait(false);
                return new FileDataReader(reader,
                    FileColumns.Distinct(header));
            }
            catch
            {
                reader.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Creates the reader of a JSON file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <returns>The reader.</returns>
        public static FileDataReader CreateJson(string filename)
        {
            var columns = FileColumns.ReadJson(filename,
                null);
            return new FileDataReader(new JsonTextRowReader(filename),
                columns);
        }

        /// <summary>
        /// Creates the reader of a JSON file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The reader.</returns>
        public static async Task<FileDataReader> CreateJsonAsync(string filename,
            CancellationToken cancellationToken)
        {
            var columns = await FileColumns.ReadJsonAsync(filename,
                null,
                cancellationToken).ConfigureAwait(false);
            return new FileDataReader(new JsonTextRowReader(filename),
                columns);
        }

        /// <summary>
        /// Creates the reader of an XML file.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <returns>The reader.</returns>
        public static FileDataReader CreateXml(string filename)
        {
            var columns = FileColumns.ReadXml(filename,
                null);
            return new FileDataReader(new XmlRowReader(filename),
                columns);
        }

        /// <summary>
        /// Creates the reader of an XML file in an asynchronous way.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The reader.</returns>
        public static async Task<FileDataReader> CreateXmlAsync(string filename,
            CancellationToken cancellationToken)
        {
            var columns = await FileColumns.ReadXmlAsync(filename,
                null,
                cancellationToken).ConfigureAwait(false);
            return new FileDataReader(new XmlRowReader(filename),
                columns);
        }

        #endregion
    }
}
