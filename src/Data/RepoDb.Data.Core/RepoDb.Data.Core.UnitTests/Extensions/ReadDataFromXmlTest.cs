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

namespace RepoDb.Data.Core.UnitTests.Extensions
{
    /// <summary>
    /// Tests of the Xml reading extension methods.
    /// </summary>
    [TestClass]
    public class ReadDataFromXmlTest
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
        /// Test: Read data from xml returns the columns.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ReturnsTheColumns()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromXml(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    Enumerable.Range(0,
                            reader.FieldCount)
                        .Select(reader.GetName)));
        }

        /// <summary>
        /// Test: Read data from xml returns the values as text.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromXml(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from xml returns every row.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ReturnsEveryRow()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromXml(path);
            var count = 0;

            // Act
            while (reader.Read())
            {
                count++;
            }

            // Assert
            Assert.AreEqual(2,
                count);
        }

        /// <summary>
        /// Test: Read data from xml async returns the values as text.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();
            using var reader = await connection.ReadDataFromXmlAsync(path);

            // Act
            await reader.ReadAsync();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read columns from xml returns the names.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromXml(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read columns from xml async returns the names.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromXmlAsync_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();

            // Act
            var columns = await connection.ReadColumnsFromXmlAsync(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read data from xml throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadDataFromXml(path));
        }

        /// <summary>
        /// Test: Read data from xml throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadDataFromXml("missing.file"));
        }

        /// <summary>
        /// Test: Read data from xml async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadDataFromXmlAsync(""));
        }

        /// <summary>
        /// Test: Read data from xml async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadDataFromXmlAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read columns from xml throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadColumnsFromXml(path));
        }

        /// <summary>
        /// Test: Read columns from xml throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadColumnsFromXml("missing.file"));
        }

        /// <summary>
        /// Test: Read columns from xml async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromXmlAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadColumnsFromXmlAsync(""));
        }

        /// <summary>
        /// Test: Read columns from xml async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromXmlAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("<r><x><Id>007</Id><Name>A</Name></x><x><Id>2</Id><Name>B</Name></x></r>");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadColumnsFromXmlAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read data from xml throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("<r><x>");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FormatException>(() => connection.ReadDataFromXml(path));
        }

        /// <summary>
        /// Test: Read data from xml async throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("<r><x>");
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<FormatException>(() => connection.ReadDataFromXmlAsync(path));
        }

        /// <summary>
        /// Test: Read data from xml includes a column that appears later.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_IncludesAColumnThatAppearsLater()
        {
            // Setup
            var path = _files.Write("<r><x><Id>1</Id></x><x><Id>2</Id><Late>3</Late></x></r>");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromXml(path);

            // Assert
            Assert.AreEqual(2,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Read columns from xml looks only at the sampled rows.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_LooksOnlyAtTheSampledRows()
        {
            // Setup
            var path = _files.Write("<r><x><Id>1</Id></x><x><Id>2</Id><Late>3</Late></x></r>");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromXml(path,
                1);

            // Assert
            Assert.HasCount(1,
                columns);
        }

        /// <summary>
        /// Test: Read columns from xml throws if the sample is zero.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_ThrowsIfTheSampleIsZero()
        {
            // Setup
            var path = _files.Write("<r><x><Id>1</Id></x><x><Id>2</Id><Late>3</Late></x></r>");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => connection.ReadColumnsFromXml(path,
                0));
        }

        /// <summary>
        /// Test: Read data from xml applies the interceptors.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("<r><x><V>a</V></x></r>");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = new FakeDbConnection().ReadDataFromXml(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from xml reports the progress.
        /// </summary>
        [TestMethod]
        public void ReadDataFromXml_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("<r><x><V>a</V></x></r>");
            var count = 0L;
            using var reader = new FakeDbConnection().ReadDataFromXml(path,
                progressCallback: progress => count = progress.RowCount);

            // Act
            while (reader.Read())
            {
            }

            // Assert
            Assert.AreEqual(1L,
                count);
        }

        /// <summary>
        /// Test: Read data from xml async applies the interceptors.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("<r><x><V>a</V></x></r>");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = await new FakeDbConnection().ReadDataFromXmlAsync(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from xml async reports the progress.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromXmlAsync_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("<r><x><V>a</V></x></r>");
            var count = 0L;
            using var reader = await new FakeDbConnection().ReadDataFromXmlAsync(path,
                progressCallback: progress => count = progress.RowCount);

            // Act
            while (reader.Read())
            {
            }

            // Assert
            Assert.AreEqual(1L,
                count);
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Asserts that the call is cancelled.
        /// </summary>
        /// <param name="call">The call.</param>
        /// <returns>A task.</returns>
        private static async Task ThrowsCancellationAsync(Func<Task> call)
        {
            try
            {
                await call();
                Assert.Fail("The call was not cancelled.");
            }
            catch (OperationCanceledException)
            {
            }
        }

        #endregion
    }
}
