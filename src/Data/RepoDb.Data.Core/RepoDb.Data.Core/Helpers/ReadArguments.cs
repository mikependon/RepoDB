#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Data;
using System.IO;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Validates the arguments of the <c>ReadDataFrom*</c> and <c>ReadColumnsFrom*</c> operations.
    /// </summary>
    internal static class ReadArguments
    {
        #region Public Methods

        /// <summary>
        /// Validates the connection and the file.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        public static void Validate(IDbConnection connection,
            string filename)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection));
            }

            ValidateFile(filename);
        }

        /// <summary>
        /// Validates the arguments of a CSV file.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="separator">The character that separates the fields.</param>
        public static void Validate(IDbConnection connection,
            string filename,
            char separator)
        {
            Validate(connection,
                filename);
            new CsvImportSource(filename,
                separator).Validate();
        }

        /// <summary>
        /// Validates the arguments of a column listing.
        /// </summary>
        /// <param name="connection">The connection that the method extends. It is not used to read the file.</param>
        /// <param name="filename">The path of the file.</param>
        /// <param name="sampleRows">The number of rows to look at, or <c>null</c> to read the whole file.</param>
        public static void Validate(IDbConnection connection,
            string filename,
            int? sampleRows)
        {
            Validate(connection,
                filename);
            if (sampleRows < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(sampleRows),
                    "The number of sampled rows must be at least 1.");
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Validates that the file is given and exists.
        /// </summary>
        /// <param name="filename">The path of the file.</param>
        private static void ValidateFile(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentNullException(nameof(filename));
            }

            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"The file '{filename}' does not exist.",
                    filename);
            }
        }

        #endregion
    }
}
