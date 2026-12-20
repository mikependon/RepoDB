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
    /// Contains the extension methods of <see cref="IDbConnection"/> for reading the rows of a JSON file.
    /// </summary>
    public static class ReadDataFromJsonExtension
    {
        #region Public Methods

        /// <summary>
        /// Reads the rows of a JSON file as a forward-only reader of text values.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="dataInterceptors">The interceptors that change the values of every row, in order, or <c>null</c>. They must not add, remove or reorder columns.</param>
        /// <param name="progressCallback">The callback raised every 10,000 rows and at the end, or <c>null</c>.</param>
        /// <returns>The reader, to be disposed by the caller.</returns>
        public static DbDataReader ReadDataFromJson(this IDbConnection connection,
            string filename,
            IList<IDataInterceptor<Row>> dataInterceptors = null,
            Action<ReadProgress> progressCallback = null)
        {
            ReadArguments.Validate(connection,
                filename);
            var observer = new RowObserver(dataInterceptors,
                progressCallback);
            return FileDataReaderFactory.CreateJson(filename)
                .Observe(observer);
        }

        /// <summary>
        /// Reads the rows of a JSON file as a forward-only reader, in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="dataInterceptors">The interceptors that change the values of every row, in order, or <c>null</c>. They must not add, remove or reorder columns.</param>
        /// <param name="progressCallback">The callback raised every 10,000 rows and at the end, or <c>null</c>.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The reader, to be disposed by the caller.</returns>
        public static async Task<DbDataReader> ReadDataFromJsonAsync(this IDbConnection connection,
            string filename,
            IList<IDataInterceptor<Row>> dataInterceptors = null,
            Action<ReadProgress> progressCallback = null,
            CancellationToken cancellationToken = default)
        {
            ReadArguments.Validate(connection,
                filename);
            var observer = new RowObserver(dataInterceptors,
                progressCallback);
            var reader = await FileDataReaderFactory.CreateJsonAsync(filename,
                cancellationToken).ConfigureAwait(false);
            return reader.Observe(observer);
        }

        /// <summary>
        /// Reads the names of the columns of a JSON file, in the order first seen.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <returns>The names of the columns.</returns>
        public static IList<string> ReadColumnsFromJson(this IDbConnection connection,
            string filename,
            int? sampleRows = null)
        {
            ReadArguments.Validate(connection,
                filename,
                sampleRows);
            return FileColumns.ReadJson(filename,
                sampleRows);
        }

        /// <summary>
        /// Reads the names of the columns of a JSON file, in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>The names of the columns.</returns>
        public static async Task<IList<string>> ReadColumnsFromJsonAsync(this IDbConnection connection,
            string filename,
            int? sampleRows = null,
            CancellationToken cancellationToken = default)
        {
            ReadArguments.Validate(connection,
                filename,
                sampleRows);
            return await FileColumns.ReadJsonAsync(filename,
                sampleRows,
                cancellationToken).ConfigureAwait(false);
        }

        #endregion
    }
}
