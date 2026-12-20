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
    /// Tests of the Csv reading extension methods.
    /// </summary>
    [TestClass]
    public class ReadDataFromCsvTest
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
        /// Test: Read data from csv returns the columns.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReturnsTheColumns()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromCsv(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    Enumerable.Range(0,
                            reader.FieldCount)
                        .Select(reader.GetName)));
        }

        /// <summary>
        /// Test: Read data from csv returns the values as text.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromCsv(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from csv returns every row.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReturnsEveryRow()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromCsv(path);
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
        /// Test: Read data from csv async returns the values as text.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();
            using var reader = await connection.ReadDataFromCsvAsync(path);

            // Act
            await reader.ReadAsync();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read columns from csv returns the names.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromCsv(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read columns from csv async returns the names.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromCsvAsync_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();

            // Act
            var columns = await connection.ReadColumnsFromCsvAsync(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read data from csv throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadDataFromCsv(path));
        }

        /// <summary>
        /// Test: Read data from csv throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadDataFromCsv("missing.file"));
        }

        /// <summary>
        /// Test: Read data from csv async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadDataFromCsvAsync(""));
        }

        /// <summary>
        /// Test: Read data from csv async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadDataFromCsvAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read columns from csv throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadColumnsFromCsv(path));
        }

        /// <summary>
        /// Test: Read columns from csv throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadColumnsFromCsv("missing.file"));
        }

        /// <summary>
        /// Test: Read columns from csv async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromCsvAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadColumnsFromCsvAsync(""));
        }

        /// <summary>
        /// Test: Read columns from csv async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromCsvAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("Id,Name\n007,A\n2,B");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadColumnsFromCsvAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read data from csv throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => connection.ReadDataFromCsv(path));
        }

        /// <summary>
        /// Test: Read data from csv async throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("");
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => connection.ReadDataFromCsvAsync(path));
        }

        /// <summary>
        /// Test: Read data from csv uses the separator.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_UsesTheSeparator()
        {
            // Setup
            var path = _files.Write("Id;Name\n1;A");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromCsv(path,
                ';');

            // Assert
            Assert.AreEqual(2,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Read columns from csv uses the separator.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_UsesTheSeparator()
        {
            // Setup
            var path = _files.Write("Id;Name\n1;A");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromCsv(path,
                ';');

            // Assert
            Assert.HasCount(2,
                columns);
        }

        /// <summary>
        /// Test: Read data from csv throws if the separator is a quote.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ThrowsIfTheSeparatorIsAQuote()
        {
            // Setup
            var path = _files.Write("Id;Name\n1;A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentException>(() => connection.ReadDataFromCsv(path,
                '"'));
        }

        /// <summary>
        /// Test: Read columns from csv throws if the separator is a line break.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromCsv_ThrowsIfTheSeparatorIsALineBreak()
        {
            // Setup
            var path = _files.Write("Id;Name\n1;A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentException>(() => connection.ReadColumnsFromCsv(path,
                '\n'));
        }

        /// <summary>
        /// Test: Read data from csv reads a quoted field.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReadsAQuotedField()
        {
            // Setup
            var path = _files.Write("Id,Name,Note\n1,\"A, \"\"B\"\"\nC\",");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("A, \"B\"\nC",
                reader["Name"]);
        }

        /// <summary>
        /// Test: Read data from csv reads an empty field as d b null.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReadsAnEmptyFieldAsDBNull()
        {
            // Setup
            var path = _files.Write("Id,Name,Note\n1,\"A, \"\"B\"\"\nC\",");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            reader.Read();

            // Assert
            Assert.IsTrue(reader.IsDBNull(2));
        }

        /// <summary>
        /// Test: Read data from csv throws if a row has too many fields.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ThrowsIfARowHasTooManyFields()
        {
            // Setup
            var path = _files.Write("Id\n1,2");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act/Assert
            Assert.Throws<FormatException>(() => reader.Read());
        }

        /// <summary>
        /// Test: Read data from csv applies the interceptors.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("V\na");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = new FakeDbConnection().ReadDataFromCsv(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from csv reports the progress.
        /// </summary>
        [TestMethod]
        public void ReadDataFromCsv_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("V\na");
            var count = 0L;
            using var reader = new FakeDbConnection().ReadDataFromCsv(path,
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
        /// Test: Read data from csv async applies the interceptors.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("V\na");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = await new FakeDbConnection().ReadDataFromCsvAsync(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from csv async reports the progress.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromCsvAsync_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("V\na");
            var count = 0L;
            using var reader = await new FakeDbConnection().ReadDataFromCsvAsync(path,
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
