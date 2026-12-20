#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data.Helpers;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the creation of the file readers.
    /// </summary>
    [TestClass]
    public class FileDataReaderFactoryTest
    {
        #region Private Variables

        private readonly TempFiles _files = new TempFiles();

        #endregion

        #region Public Methods

        /// <summary>
        /// Deletes the temporary files.
        /// </summary>
        [TestCleanup]
        public void Cleanup() =>
            _files.Dispose();

        /// <summary>
        /// Test: Create csv creates the reader.
        /// </summary>
        [TestMethod]
        public void CreateCsv_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("A\n1");

            // Act
            using var reader = FileDataReaderFactory.CreateCsv(path,
                ',');

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Create csv async creates the reader.
        /// </summary>
        [TestMethod]
        public async Task CreateCsvAsync_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("A\n1");

            // Act
            using var reader = await FileDataReaderFactory.CreateCsvAsync(path,
                ',',
                CancellationToken.None);

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Create json creates the reader.
        /// </summary>
        [TestMethod]
        public void CreateJson_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("[{\"A\":1}]");

            // Act
            using var reader = FileDataReaderFactory.CreateJson(path);

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Create json async creates the reader.
        /// </summary>
        [TestMethod]
        public async Task CreateJsonAsync_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("[{\"A\":1}]");

            // Act
            using var reader = await FileDataReaderFactory.CreateJsonAsync(path,
                CancellationToken.None);

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Create xml creates the reader.
        /// </summary>
        [TestMethod]
        public void CreateXml_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("<r><x><A>1</A></x></r>");

            // Act
            using var reader = FileDataReaderFactory.CreateXml(path);

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Create xml async creates the reader.
        /// </summary>
        [TestMethod]
        public async Task CreateXmlAsync_CreatesTheReader()
        {
            // Setup
            var path = _files.Write("<r><x><A>1</A></x></r>");

            // Act
            using var reader = await FileDataReaderFactory.CreateXmlAsync(path,
                CancellationToken.None);

            // Assert
            Assert.AreEqual(1,
                reader.FieldCount);
        }

        #endregion
    }
}
