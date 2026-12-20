#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using RepoDb.Data.Helpers;
using RepoDb.Data.Interfaces;
using RepoDb.Data.Models;

namespace RepoDb.Data
{
    /// <summary>
    /// Contains the extension methods of <see cref="IDbConnection"/> for reading the rows of a CSV file.
    /// </summary>
    public static class ReadDataFromCsvExtension
    {
        #region Public Methods

        /// <summary>
        /// Reads the rows of a CSV file as a forward-only reader of text values.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <param name="dataInterceptors">The interceptors that change the values of every row, in order, or <c>null</c>. They must not add, remove or reorder columns.</param>
        /// <param name="progressCallback">The callback raised every 10,000 rows and at the end, or <c>null</c>.</param>
        /// <returns>The reader, to be disposed by the caller.</returns>
        public static DbDataReader ReadDataFromCsv(this IDbConnection connection,
            string filename,
            char separator = ',',
            IList<IDataInterceptor<Row>> dataInterceptors = null,
            Action<ReadProgress> progressCallback = null)
        {
            ReadArguments.Validate(connection,
                filename,
                separator);
            var observer = new RowObserver(dataInterceptors,
                progressCallback);
            return FileDataReaderFactory.CreateCsv(filename,
                separator)
                .Observe(observer);
        }

        /// <summary>
        /// Reads the rows of a CSV file as a forward-only reader, in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <param name="dataInterceptors">The interceptors that change the values of every row, in order, or <c>null</c>. They must not add, remove or reorder columns.</param>
        /// <param name="progressCallback">The callback raised every 10,000 rows and at the end, or <c>null</c>.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The reader, to be disposed by the caller.</returns>
        public static async Task<DbDataReader> ReadDataFromCsvAsync(this IDbConnection connection,
            string filename,
            char separator = ',',
            IList<IDataInterceptor<Row>> dataInterceptors = null,
            Action<ReadProgress> progressCallback = null,
            CancellationToken cancellationToken = default)
        {
            ReadArguments.Validate(connection,
                filename,
                separator);
            var observer = new RowObserver(dataInterceptors,
                progressCallback);
            var reader = await FileDataReaderFactory.CreateCsvAsync(filename,
                separator,
                cancellationToken).ConfigureAwait(false);
            return reader.Observe(observer);
        }

        /// <summary>
        /// Reads the names of the columns from the header of a CSV file.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <returns>The names of the columns.</returns>
        public static IList<string> ReadColumnsFromCsv(this IDbConnection connection,
            string filename,
            char separator = ',')
        {
            ReadArguments.Validate(connection,
                filename,
                separator);
            return FileColumns.ReadCsv(filename,
                separator);
        }

        /// <summary>
        /// Reads the names of the columns from the header of a CSV file, in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The names of the columns.</returns>
        public static async Task<IList<string>> ReadColumnsFromCsvAsync(this IDbConnection connection,
            string filename,
            char separator = ',',
            CancellationToken cancellationToken = default)
        {
            ReadArguments.Validate(connection,
                filename,
                separator);
            return await FileColumns.ReadCsvAsync(filename,
                separator,
                cancellationToken).ConfigureAwait(false);
        }

        #endregion
    }
}
