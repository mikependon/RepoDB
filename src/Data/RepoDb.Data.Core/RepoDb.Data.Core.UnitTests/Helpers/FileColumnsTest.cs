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
    /// Tests of the column listing of a file.
    /// </summary>
    [TestClass]
    public class FileColumnsTest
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
        /// Test: Distinct drops blank and repeated names.
        /// </summary>
        [TestMethod]
        public void Distinct_DropsBlankAndRepeatedNames()
        {
            // Setup
            var names = new[] { "Id", "", null, "id", "Name" };

            // Act
            var columns = FileColumns.Distinct(names);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read json lists every name once.
        /// </summary>
        [TestMethod]
        public void ReadJson_ListsEveryNameOnce()
        {
            // Setup
            var path = _files.Write("[{\"A\":1},{\"a\":2,\"B\":3}]");

            // Act
            var columns = FileColumns.ReadJson(path,
                null);

            // Assert
            Assert.AreEqual("A,B",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read json async stops at the sample.
        /// </summary>
        [TestMethod]
        public async Task ReadJsonAsync_StopsAtTheSample()
        {
            // Setup
            var path = _files.Write("[{\"A\":1},{\"a\":2,\"B\":3}]");

            // Act
            var columns = await FileColumns.ReadJsonAsync(path,
                1,
                CancellationToken.None);

            // Assert
            Assert.HasCount(1,
                columns);
        }

        /// <summary>
        /// Test: Read xml lists every name once.
        /// </summary>
        [TestMethod]
        public void ReadXml_ListsEveryNameOnce()
        {
            // Setup
            var path = _files.Write("<r><x><A>1</A></x><x><a>2</a><B>3</B></x></r>");

            // Act
            var columns = FileColumns.ReadXml(path,
                null);

            // Assert
            Assert.AreEqual("A,B",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read xml async stops at the sample.
        /// </summary>
        [TestMethod]
        public async Task ReadXmlAsync_StopsAtTheSample()
        {
            // Setup
            var path = _files.Write("<r><x><A>1</A></x><x><a>2</a><B>3</B></x></r>");

            // Act
            var columns = await FileColumns.ReadXmlAsync(path,
                1,
                CancellationToken.None);

            // Assert
            Assert.HasCount(1,
                columns);
        }

        #endregion
    }
}
