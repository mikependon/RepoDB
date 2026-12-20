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
    /// Tests of the reader of the rows of a file.
    /// </summary>
    [TestClass]
    public class FileDataReaderTest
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
        /// Test: Get boolean converts the text.
        /// </summary>
        [TestMethod]
        public void GetBoolean_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\ntrue");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetBoolean(0);

            // Assert
            Assert.AreEqual(true,
                result);
        }

        /// <summary>
        /// Test: Get byte converts the text.
        /// </summary>
        [TestMethod]
        public void GetByte_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n5");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetByte(0);

            // Assert
            Assert.AreEqual((byte)5,
                result);
        }

        /// <summary>
        /// Test: Get char converts the text.
        /// </summary>
        [TestMethod]
        public void GetChar_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\nx");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetChar(0);

            // Assert
            Assert.AreEqual('x',
                result);
        }

        /// <summary>
        /// Test: Get date time converts the text.
        /// </summary>
        [TestMethod]
        public void GetDateTime_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n2026-01-02");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetDateTime(0);

            // Assert
            Assert.AreEqual(new DateTime(2026,
                    1,
                    2),
                result);
        }

        /// <summary>
        /// Test: Get decimal converts the text.
        /// </summary>
        [TestMethod]
        public void GetDecimal_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n1.5");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetDecimal(0);

            // Assert
            Assert.AreEqual(1.5m,
                result);
        }

        /// <summary>
        /// Test: Get double converts the text.
        /// </summary>
        [TestMethod]
        public void GetDouble_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n1.5");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetDouble(0);

            // Assert
            Assert.AreEqual(1.5d,
                result);
        }

        /// <summary>
        /// Test: Get float converts the text.
        /// </summary>
        [TestMethod]
        public void GetFloat_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n1.5");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetFloat(0);

            // Assert
            Assert.AreEqual(1.5f,
                result);
        }

        /// <summary>
        /// Test: Get guid converts the text.
        /// </summary>
        [TestMethod]
        public void GetGuid_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n00000000-0000-0000-0000-000000000001");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetGuid(0);

            // Assert
            Assert.AreEqual(new Guid("00000000-0000-0000-0000-000000000001"),
                result);
        }

        /// <summary>
        /// Test: Get int16 converts the text.
        /// </summary>
        [TestMethod]
        public void GetInt16_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n7");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetInt16(0);

            // Assert
            Assert.AreEqual((short)7,
                result);
        }

        /// <summary>
        /// Test: Get int32 converts the text.
        /// </summary>
        [TestMethod]
        public void GetInt32_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n7");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetInt32(0);

            // Assert
            Assert.AreEqual(7,
                result);
        }

        /// <summary>
        /// Test: Get int64 converts the text.
        /// </summary>
        [TestMethod]
        public void GetInt64_ConvertsTheText()
        {
            // Setup
            var path = _files.Write("V\n7");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetInt64(0);

            // Assert
            Assert.AreEqual(7L,
                result);
        }

        /// <summary>
        /// Test: Get string returns the text.
        /// </summary>
        [TestMethod]
        public void GetString_ReturnsTheText()
        {
            // Setup
            var path = _files.Write("V\n007");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetString(0);

            // Assert
            Assert.AreEqual("007",
                result);
        }

        /// <summary>
        /// Test: Get bytes decodes base64.
        /// </summary>
        [TestMethod]
        public void GetBytes_DecodesBase64()
        {
            // Setup
            var path = _files.Write("V\nAQID");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetBytes(0,
                0,
                new byte[8],
                0,
                8);

            // Assert
            Assert.AreEqual(3L,
                result);
        }

        /// <summary>
        /// Test: Get bytes returns the length without a buffer.
        /// </summary>
        [TestMethod]
        public void GetBytes_ReturnsTheLengthWithoutABuffer()
        {
            // Setup
            var path = _files.Write("V\nAQID");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetBytes(0,
                0,
                null,
                0,
                0);

            // Assert
            Assert.AreEqual(3L,
                result);
        }

        /// <summary>
        /// Test: Get bytes copies nothing past the end.
        /// </summary>
        [TestMethod]
        public void GetBytes_CopiesNothingPastTheEnd()
        {
            // Setup
            var path = _files.Write("V\nAQID");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetBytes(0,
                9,
                new byte[8],
                0,
                8);

            // Assert
            Assert.AreEqual(0L,
                result);
        }

        /// <summary>
        /// Test: Get chars copies the text.
        /// </summary>
        [TestMethod]
        public void GetChars_CopiesTheText()
        {
            // Setup
            var path = _files.Write("V\nabc");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetChars(0,
                1,
                new char[8],
                0,
                8);

            // Assert
            Assert.AreEqual(2L,
                result);
        }

        /// <summary>
        /// Test: Get name returns the name.
        /// </summary>
        [TestMethod]
        public void GetName_ReturnsTheName()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.GetName(1);

            // Assert
            Assert.AreEqual("Name",
                result);
        }

        /// <summary>
        /// Test: Get ordinal ignores the case.
        /// </summary>
        [TestMethod]
        public void GetOrdinal_IgnoresTheCase()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.GetOrdinal("name");

            // Assert
            Assert.AreEqual(1,
                result);
        }

        /// <summary>
        /// Test: Get field type is string.
        /// </summary>
        [TestMethod]
        public void GetFieldType_IsString()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.GetFieldType(0);

            // Assert
            Assert.AreEqual(typeof(string),
                result);
        }

        /// <summary>
        /// Test: Get data type name is string.
        /// </summary>
        [TestMethod]
        public void GetDataTypeName_IsString()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.GetDataTypeName(0);

            // Assert
            Assert.AreEqual("String",
                result);
        }

        /// <summary>
        /// Test: Indexer gets by ordinal.
        /// </summary>
        [TestMethod]
        public void Indexer_GetsByOrdinal()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader[0];

            // Assert
            Assert.AreEqual("1",
                result);
        }

        /// <summary>
        /// Test: Indexer gets by name.
        /// </summary>
        [TestMethod]
        public void Indexer_GetsByName()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader["Name"];

            // Assert
            Assert.AreEqual("A",
                result);
        }

        /// <summary>
        /// Test: Field count counts the columns.
        /// </summary>
        [TestMethod]
        public void FieldCount_CountsTheColumns()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.FieldCount;

            // Assert
            Assert.AreEqual(2,
                result);
        }

        /// <summary>
        /// Test: Depth is zero.
        /// </summary>
        [TestMethod]
        public void Depth_IsZero()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.Depth;

            // Assert
            Assert.AreEqual(0,
                result);
        }

        /// <summary>
        /// Test: Records affected is minus one.
        /// </summary>
        [TestMethod]
        public void RecordsAffected_IsMinusOne()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.RecordsAffected;

            // Assert
            Assert.AreEqual(-1,
                result);
        }

        /// <summary>
        /// Test: Next result is false.
        /// </summary>
        [TestMethod]
        public void NextResult_IsFalse()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.NextResult();

            // Assert
            Assert.AreEqual(false,
                result);
        }

        /// <summary>
        /// Test: Has rows is true before reading.
        /// </summary>
        [TestMethod]
        public void HasRows_IsTrueBeforeReading()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.HasRows;

            // Assert
            Assert.AreEqual(true,
                result);
        }

        /// <summary>
        /// Test: Has rows stays true after the last row.
        /// </summary>
        [TestMethod]
        public void HasRows_StaysTrueAfterTheLastRow()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();
            reader.Read();

            // Act
            var result = reader.HasRows;

            // Assert
            Assert.AreEqual(true,
                result);
        }

        /// <summary>
        /// Test: Has rows is false with only a header.
        /// </summary>
        [TestMethod]
        public void HasRows_IsFalseWithOnlyAHeader()
        {
            // Setup
            var path = _files.Write("Id");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.HasRows;

            // Assert
            Assert.AreEqual(false,
                result);
        }

        /// <summary>
        /// Test: Read does not skip the row that has rows read ahead.
        /// </summary>
        [TestMethod]
        public void Read_DoesNotSkipTheRowThatHasRowsReadAhead()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            var any = reader.HasRows;
            reader.Read();

            // Act
            var result = reader.GetString(0);

            // Assert
            Assert.AreEqual("1",
                result);
        }

        /// <summary>
        /// Test: Read is false after the last row.
        /// </summary>
        [TestMethod]
        public void Read_IsFalseAfterTheLastRow()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.Read();

            // Assert
            Assert.AreEqual(false,
                result);
        }

        /// <summary>
        /// Test: Get values copies the values.
        /// </summary>
        [TestMethod]
        public void GetValues_CopiesTheValues()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.GetValues(new object[5]);

            // Assert
            Assert.AreEqual(2,
                result);
        }

        /// <summary>
        /// Test: Get enumerator enumerates the rows.
        /// </summary>
        [TestMethod]
        public void GetEnumerator_EnumeratesTheRows()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = reader.Cast<object>()
                .Count();

            // Assert
            Assert.AreEqual(1,
                result);
        }

        /// <summary>
        /// Test: Is d b null is false for a value.
        /// </summary>
        [TestMethod]
        public void IsDBNull_IsFalseForAValue()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act
            var result = reader.IsDBNull(0);

            // Assert
            Assert.AreEqual(false,
                result);
        }

        /// <summary>
        /// Test: Close closes the reader.
        /// </summary>
        [TestMethod]
        public void Close_ClosesTheReader()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            reader.Close();

            // Assert
            Assert.IsTrue(reader.IsClosed);
        }

        /// <summary>
        /// Test: Dispose releases the file.
        /// </summary>
        [TestMethod]
        public void Dispose_ReleasesTheFile()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            reader.Dispose();

            // Assert
            using var stream = File.Open(path,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None);
            Assert.IsTrue(stream.CanWrite);
        }

        /// <summary>
        /// Test: Read throws if closed.
        /// </summary>
        [TestMethod]
        public void Read_ThrowsIfClosed()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Close();

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => reader.Read());
        }

        /// <summary>
        /// Test: Get value throws without a current row.
        /// </summary>
        [TestMethod]
        public void GetValue_ThrowsWithoutACurrentRow()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => reader.GetValue(0));
        }

        /// <summary>
        /// Test: Get ordinal throws for an unknown name.
        /// </summary>
        [TestMethod]
        public void GetOrdinal_ThrowsForAnUnknownName()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act/Assert
            Assert.Throws<IndexOutOfRangeException>(() => reader.GetOrdinal("x"));
        }

        /// <summary>
        /// Test: Get int32 throws for an empty text.
        /// </summary>
        [TestMethod]
        public void GetInt32_ThrowsForAnEmptyText()
        {
            // Setup
            var path = _files.Write("V\n\"\"");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act/Assert
            Assert.Throws<InvalidCastException>(() => reader.GetInt32(0));
        }

        /// <summary>
        /// Test: Get string throws for d b null.
        /// </summary>
        [TestMethod]
        public void GetString_ThrowsForDBNull()
        {
            // Setup
            var path = _files.Write("V,W\n,1");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act/Assert
            Assert.Throws<InvalidCastException>(() => reader.GetString(0));
        }

        /// <summary>
        /// Test: Get int32 throws for a text that is not a number.
        /// </summary>
        [TestMethod]
        public void GetInt32_ThrowsForATextThatIsNotANumber()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            reader.Read();

            // Act/Assert
            Assert.Throws<FormatException>(() => reader.GetInt32(1));
        }

        /// <summary>
        /// Test: Read async reads the row.
        /// </summary>
        [TestMethod]
        public async Task ReadAsync_ReadsTheRow()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);

            // Act
            var result = await reader.ReadAsync();

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Test: Read async throws if cancelled.
        /// </summary>
        [TestMethod]
        public async Task ReadAsync_ThrowsIfCancelled()
        {
            // Setup
            var path = _files.Write("Id,Name\n1,A");
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            using var source = new CancellationTokenSource();
            source.Cancel();

            // Act/Assert
            await Assert.ThrowsAsync<OperationCanceledException>(() => reader.ReadAsync(source.Token));
        }

        /// <summary>
        /// Test: Read streams more than one block.
        /// </summary>
        [TestMethod]
        public void Read_StreamsMoreThanOneBlock()
        {
            // Setup
            var path = _files.Write("Id\n" + string.Join("\n",
                Enumerable.Range(1,
                    100000)));
            using var reader = new FakeDbConnection().ReadDataFromCsv(path);
            var last = 0;

            // Act
            while (reader.Read())
            {
                last = reader.GetInt32(0);
            }

            // Assert
            Assert.AreEqual(100000,
                last);
        }

        /// <summary>
        /// Test: Observe gives the intercepted value.
        /// </summary>
        [TestMethod]
        public void Observe_GivesTheInterceptedValue()
        {
            // Setup
            var path = _files.Write("V\n1");
            var observer = new RowObserver(new[] { new FuncInterceptor(row =>
            {
                row[0] = 2;
                return row;
            }) },
                null);
            using var reader = FileDataReaderFactory.CreateCsv(path,
                    ',')
                .Observe(observer);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual(2,
                reader.GetInt32(0));
        }

        /// <summary>
        /// Test: Get field type is object when intercepted.
        /// </summary>
        [TestMethod]
        public void GetFieldType_IsObjectWhenIntercepted()
        {
            // Setup
            var path = _files.Write("V\n1");
            var observer = new RowObserver(new[] { new FuncInterceptor(row =>
            {
                row[0] = 2;
                return row;
            }) },
                null);
            using var reader = FileDataReaderFactory.CreateCsv(path,
                    ',')
                .Observe(observer);

            // Act
            var result = reader.GetFieldType(0);

            // Assert
            Assert.AreEqual(typeof(object),
                result);
        }

        /// <summary>
        /// Test: Has rows does not run the observer.
        /// </summary>
        [TestMethod]
        public void HasRows_DoesNotRunTheObserver()
        {
            // Setup
            var path = _files.Write("V\n1");
            var calls = 0;
            var observer = new RowObserver(new[] { new FuncInterceptor(row =>
            {
                calls++;
                return row;
            }) },
                null);
            using var reader = FileDataReaderFactory.CreateCsv(path,
                    ',')
                .Observe(observer);

            // Act
            var any = reader.HasRows;

            // Assert
            Assert.AreEqual(0,
                calls);
        }

        #endregion
    }
}
