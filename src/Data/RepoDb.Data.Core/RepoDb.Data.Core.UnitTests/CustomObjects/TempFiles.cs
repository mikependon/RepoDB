#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.IO;

namespace RepoDb.Data.Core.UnitTests.CustomObjects
{
    /// <summary>
    /// Creates temporary files and deletes them when disposed.
    /// </summary>
    public sealed class TempFiles : IDisposable
    {
        #region Private Variables

        private readonly List<string> _files = new List<string>();

        #endregion

        #region Public Methods

        /// <summary>
        /// Writes a text into a new file.
        /// </summary>
        /// <param name="text">The content of the file.</param>
        /// <returns>The path of the file.</returns>
        public string Write(string text)
        {
            var path = Path.Combine(Path.GetTempPath(),
                "repodb_read_" + Guid.NewGuid().ToString("N"));
            File.WriteAllText(path,
                text);
            _files.Add(path);
            return path;
        }

        /// <summary>
        /// Deletes the files.
        /// </summary>
        public void Dispose()
        {
            foreach (var file in _files)
            {
                File.Delete(file);
            }
        }

        #endregion
    }
}
