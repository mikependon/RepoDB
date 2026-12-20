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
    /// Tests of the text reader of a JSON file.
    /// </summary>
    [TestClass]
    public class JsonTextRowReaderTest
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
        /// Test: Next keeps the text of a number.
        /// </summary>
        [TestMethod]
        public void Next_KeepsTheTextOfANumber()
        {
            // Setup
            var path = _files.Write("[{\"V\":1.50}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual("1.50",
                values[0]);
        }

        /// <summary>
        /// Test: Next gives the text of a boolean.
        /// </summary>
        [TestMethod]
        public void Next_GivesTheTextOfABoolean()
        {
            // Setup
            var path = _files.Write("[{\"V\":true}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual("true",
                values[0]);
        }

        /// <summary>
        /// Test: Next gives a string.
        /// </summary>
        [TestMethod]
        public void Next_GivesAString()
        {
            // Setup
            var path = _files.Write("[{\"V\":\"a\"}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual("a",
                values[0]);
        }

        /// <summary>
        /// Test: Next gives null.
        /// </summary>
        [TestMethod]
        public void Next_GivesNull()
        {
            // Setup
            var path = _files.Write("[{\"V\":null}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual(null,
                values[0]);
        }

        /// <summary>
        /// Test: Next unwraps a typed value.
        /// </summary>
        [TestMethod]
        public void Next_UnwrapsATypedValue()
        {
            // Setup
            var path = _files.Write("[{\"V\":{\"type\":\"Int32\",\"value\":5}}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual("5",
                values[0]);
        }

        /// <summary>
        /// Test: Next gives the raw text of an array.
        /// </summary>
        [TestMethod]
        public void Next_GivesTheRawTextOfAnArray()
        {
            // Setup
            var path = _files.Write("[{\"V\":[1]}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = reader.Next(index,
                1);

            // Assert
            Assert.AreEqual("[1]",
                values[0]);
        }

        /// <summary>
        /// Test: Next async gives the values.
        /// </summary>
        [TestMethod]
        public async Task NextAsync_GivesTheValues()
        {
            // Setup
            var path = _files.Write("[{\"V\":1}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            var values = await reader.NextAsync(index,
                1,
                CancellationToken.None);

            // Assert
            Assert.AreEqual("1",
                values[0]);
        }

        /// <summary>
        /// Test: Row number counts the rows.
        /// </summary>
        [TestMethod]
        public void RowNumber_CountsTheRows()
        {
            // Setup
            var path = _files.Write("[{\"V\":1}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            reader.Next(index,
                1);

            // Assert
            Assert.AreEqual(1L,
                reader.RowNumber);
        }

        /// <summary>
        /// Test: Dispose releases the file.
        /// </summary>
        [TestMethod]
        public void Dispose_ReleasesTheFile()
        {
            // Setup
            var path = _files.Write("[{\"V\":1}]");
            using var reader = new JsonTextRowReader(path);
            var index = new Dictionary<string, int> { ["V"] = 0 };

            // Act
            reader.Dispose();

            // Assert
            using var stream = File.Open(path,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None);
            Assert.IsTrue(stream.CanWrite);
        }

        #endregion
    }
}
