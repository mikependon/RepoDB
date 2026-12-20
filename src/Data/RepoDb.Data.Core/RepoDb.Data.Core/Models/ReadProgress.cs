#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;

namespace RepoDb.Data.Models
{
    /// <summary>
    /// The progress of reading the rows of a file.
    /// </summary>
    public class ReadProgress
    {
        #region Properties

        /// <summary>
        /// Gets the number of rows read so far.
        /// </summary>
        public long RowCount { get; internal set; }

        /// <summary>
        /// Gets the UTC time when the reader was created.
        /// </summary>
        public DateTime Start { get; internal set; }

        #endregion
    }
}
