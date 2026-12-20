#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data.Helpers;
using RepoDb.Data;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the repeated names of a CSV header.
    /// </summary>
    [TestClass]
    public class CsvHeaderTest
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
        /// Test: Unique numbers the repeated names.
        /// </summary>
        [TestMethod]
        public void Unique_NumbersTheRepeatedNames()
        {
            // Setup
            var header = new[] { "Name", "name", "Name" };

            // Act
            var names = CsvHeader.Unique(header);
            var result = string.Join(",",
                names);

            // Assert
            Assert.AreEqual("Name,name_2,Name_3",
                result);
        }

        /// <summary>
        /// Test: Unique skips a suffix that the header has.
        /// </summary>
        [TestMethod]
        public void Unique_SkipsASuffixThatTheHeaderHas()
        {
            // Setup
            var header = new[] { "Name", "Name", "Name_2" };

            // Act
            var names = CsvHeader.Unique(header);
            var result = string.Join(",",
                names);

            // Assert
            Assert.AreEqual("Name,Name_3,Name_2",
                result);
        }

        /// <summary>
        /// Test: Unique keeps blank names.
        /// </summary>
        [TestMethod]
        public void Unique_KeepsBlankNames()
        {
            // Setup
            var header = new[] { "", "" };

            // Act
            var names = CsvHeader.Unique(header);
            var result = string.Join(",",
                names);

            // Assert
            Assert.AreEqual(",",
                result);
        }

        /// <summary>
        /// Test: Read data from csv keeps both values of a repeated name.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_KeepsBothValuesOfARepeatedName()
        {
            // Setup
            var path = _files.Write("Name,Name\nA,B");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromCsv(path);

            // Act
            reader.Read();
            var result = string.Join(",",
                reader["Name"],
                reader["Name_2"]);

            // Assert
            Assert.AreEqual("A,B",
                result);
        }

        /// <summary>
        /// Test: Read columns from csv lists the renamed name.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_ListsTheRenamedName()
        {
            // Setup
            var path = _files.Write("Name,Name\nA,B");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromCsv(path);
            var result = string.Join(",",
                columns);

            // Assert
            Assert.AreEqual("Name,Name_2",
                result);
        }

        /// <summary>
        /// Test: Read columns from csv async lists the renamed name.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromCsvAsync_ListsTheRenamedName()
        {
            // Setup
            var path = _files.Write("Name,Name\nA,B");
            var connection = new FakeDbConnection();

            // Act
            var columns = await connection.ReadColumnsFromCsvAsync(path);
            var result = string.Join(",",
                columns);

            // Assert
            Assert.AreEqual("Name,Name_2",
                result);
        }

        #endregion
    }
}
