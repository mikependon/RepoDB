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
    /// Tests of the Json reading extension methods.
    /// </summary>
    [TestClass]
    public class ReadDataFromJsonTest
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
        /// Test: Read data from json returns the columns.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ReturnsTheColumns()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromJson(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    Enumerable.Range(0,
                            reader.FieldCount)
                        .Select(reader.GetName)));
        }

        /// <summary>
        /// Test: Read data from json returns the values as text.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromJson(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json returns every row.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ReturnsEveryRow()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();
            using var reader = connection.ReadDataFromJson(path);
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
        /// Test: Read data from json async returns the values as text.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_ReturnsTheValuesAsText()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();
            using var reader = await connection.ReadDataFromJsonAsync(path);

            // Act
            await reader.ReadAsync();

            // Assert
            Assert.AreEqual("007",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read columns from json returns the names.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromJson_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromJson(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read columns from json async returns the names.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromJsonAsync_ReturnsTheNames()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();

            // Act
            var columns = await connection.ReadColumnsFromJsonAsync(path);

            // Assert
            Assert.AreEqual("Id,Name",
                string.Join(",",
                    columns));
        }

        /// <summary>
        /// Test: Read data from json throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadDataFromJson(path));
        }

        /// <summary>
        /// Test: Read data from json throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadDataFromJson("missing.file"));
        }

        /// <summary>
        /// Test: Read data from json async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadDataFromJsonAsync(""));
        }

        /// <summary>
        /// Test: Read data from json async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadDataFromJsonAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read columns from json throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromJson_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ((IDbConnection)null).ReadColumnsFromJson(path));
        }

        /// <summary>
        /// Test: Read columns from json throws if the file does not exist.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromJson_ThrowsIfTheFileDoesNotExist()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FileNotFoundException>(() => connection.ReadColumnsFromJson("missing.file"));
        }

        /// <summary>
        /// Test: Read columns from json async throws if the file name is empty.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromJsonAsync_ThrowsIfTheFileNameIsEmpty()
        {
            // Setup
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => connection.ReadColumnsFromJsonAsync(""));
        }

        /// <summary>
        /// Test: Read columns from json async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadColumnsFromJsonAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("[{\"Id\":\"007\",\"Name\":\"A\"},{\"Id\":2,\"Name\":\"B\"}]");
            var connection = new FakeDbConnection();
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await ThrowsCancellationAsync(() => connection.ReadColumnsFromJsonAsync(path,
                cancellationToken: source.Token));
        }

        /// <summary>
        /// Test: Read data from json throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("{");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<FormatException>(() => connection.ReadDataFromJson(path));
        }

        /// <summary>
        /// Test: Read data from json async throws if the file is not valid.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_ThrowsIfTheFileIsNotValid()
        {
            // Setup
            var path = _files.Write("{");
            var connection = new FakeDbConnection();

            // Act/Assert
            await Assert.ThrowsAsync<FormatException>(() => connection.ReadDataFromJsonAsync(path));
        }

        /// <summary>
        /// Test: Read data from json includes a column that appears later.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_IncludesAColumnThatAppearsLater()
        {
            // Setup
            var path = _files.Write("[{\"Id\":1},{\"Id\":2,\"Late\":3}]");
            var connection = new FakeDbConnection();

            // Act
            using var reader = connection.ReadDataFromJson(path);

            // Assert
            Assert.AreEqual(2,
                reader.FieldCount);
        }

        /// <summary>
        /// Test: Read columns from json looks only at the sampled rows.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromJson_LooksOnlyAtTheSampledRows()
        {
            // Setup
            var path = _files.Write("[{\"Id\":1},{\"Id\":2,\"Late\":3}]");
            var connection = new FakeDbConnection();

            // Act
            var columns = connection.ReadColumnsFromJson(path,
                1);

            // Assert
            Assert.HasCount(1,
                columns);
        }

        /// <summary>
        /// Test: Read columns from json throws if the sample is zero.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromJson_ThrowsIfTheSampleIsZero()
        {
            // Setup
            var path = _files.Write("[{\"Id\":1},{\"Id\":2,\"Late\":3}]");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => connection.ReadColumnsFromJson(path,
                0));
        }

        /// <summary>
        /// Test: Read data from json applies the interceptors.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("[{\"V\":\"a\"}]");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = new FakeDbConnection().ReadDataFromJson(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json reports the progress.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("[{\"V\":\"a\"}]");
            var count = 0L;
            using var reader = new FakeDbConnection().ReadDataFromJson(path,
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
        /// Test: Read data from json async applies the interceptors.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_AppliesTheInterceptors()
        {
            // Setup
            var path = _files.Write("[{\"V\":\"a\"}]");
            var interceptor = new FuncInterceptor(row =>
            {
                row["V"] = "b";
                return row;
            });
            using var reader = await new FakeDbConnection().ReadDataFromJsonAsync(path,
                dataInterceptors: new[] { interceptor });

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("b",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json async reports the progress.
        /// </summary>
        [TestMethod]
        public async Task ReadDataFromJsonAsync_ReportsTheProgress()
        {
            // Setup
            var path = _files.Write("[{\"V\":\"a\"}]");
            var count = 0L;
            using var reader = await new FakeDbConnection().ReadDataFromJsonAsync(path,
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
