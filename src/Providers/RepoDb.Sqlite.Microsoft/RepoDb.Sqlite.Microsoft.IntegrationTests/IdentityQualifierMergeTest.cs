#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Sqlite.Microsoft.IntegrationTests.Setup;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.Sqlite.Microsoft.IntegrationTests
{
    /// <summary>
    /// Verifies that 'Merge' and 'MergeAll' keep the identity value of a new row when the identity column is a qualifier.
    /// </summary>
    [TestClass]
    public class IdentityQualifierMergeTest
    {
        private const string TableName = "IdentityQualifierOrder";

        public class IdentityQualifierOrder
        {
            public long Id { get; set; }
            public string Name { get; set; }
        }

        #region Private Methods

        private static SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection("Data Source=:memory:;");
            connection.Open();
            connection.ExecuteNonQuery($"CREATE TABLE [{TableName}] ([Id] INTEGER PRIMARY KEY AUTOINCREMENT, [Name] TEXT);");
            return connection;
        }

        private static string[] ReadRows(SqliteConnection connection) =>
            connection.ExecuteQuery<IdentityQualifierOrder>($"SELECT [Id], [Name] FROM [{TableName}] ORDER BY [Id]")
                .Select(order => $"{order.Id}:{order.Name}")
                .ToArray();

        private static object[] CreateExpandoRows(string name)
        {
            dynamic row = new ExpandoObject();
            row.Id = 11075L;
            row.Name = name;
            return new object[] { row };
        }

        // Row 1 is matched, rows 50 and 60 are new with a value, the rows with 0 are new without a value
        private static List<IdentityQualifierOrder> CreateMixedRows() =>
            new List<IdentityQualifierOrder>
            {
                new IdentityQualifierOrder { Id = 0, Name = "gen-a" },
                new IdentityQualifierOrder { Id = 50, Name = "value-a" },
                new IdentityQualifierOrder { Id = 1, Name = "matched" },
                new IdentityQualifierOrder { Id = 0, Name = "gen-b" },
                new IdentityQualifierOrder { Id = 60, Name = "value-b" }
            };

        private static void AssertMixedRows(SqliteConnection connection,
            List<IdentityQualifierOrder> orders)
        {
            var rows = connection.ExecuteQuery<IdentityQualifierOrder>($"SELECT [Id], [Name] FROM [{TableName}]").ToList();

            Assert.AreEqual(orders.Count, rows.Count);
            Assert.AreEqual(1, orders.Single(order => order.Name == "matched").Id);
            Assert.AreEqual(50, orders.Single(order => order.Name == "value-a").Id);
            Assert.AreEqual(60, orders.Single(order => order.Name == "value-b").Id);

            foreach (var order in orders)
            {
                Assert.AreNotEqual(0, order.Id);
                Assert.AreEqual(order.Name, rows.Single(row => row.Id == order.Id).Name);
            }
        }

        #endregion

        #region Initialize

        [TestInitialize]
        public void Initialize()
        {
            Database.Initialize();
        }

        #endregion

        #region Synchronous

        [TestMethod]
        public void TestSqliteConnectionMergeAllViaTableNameRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.MergeAll(TableName, CreateExpandoRows("run1"), qualifiers: Field.From("Id"));
            connection.MergeAll(TableName, CreateExpandoRows("run2"), qualifiers: Field.From("Id"));

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestSqliteConnectionMergeRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var first = connection.Merge<IdentityQualifierOrder, long>(TableName, new IdentityQualifierOrder { Id = 11075, Name = "run1" });
            connection.Merge(TableName, new IdentityQualifierOrder { Id = 11075, Name = "run2" });

            // Assert
            Assert.AreEqual(11075, first);
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestSqliteConnectionMergeAllWithMixedRows()
        {
            // Setup
            using var connection = CreateConnection();
            connection.Insert(TableName, new IdentityQualifierOrder { Name = "seed" });
            var orders = CreateMixedRows();

            // Act
            connection.MergeAll(TableName, orders);

            // Assert
            AssertMixedRows(connection, orders);
        }

        [TestMethod]
        public void TestSqliteConnectionMergeViaNaturalKeyKeepsGeneratedIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Merge(TableName, new IdentityQualifierOrder { Id = 11075, Name = "natural" }, qualifiers: Field.From("Name"));

            // Assert
            CollectionAssert.AreEqual(new[] { "1:natural" }, ReadRows(connection));
        }

        #endregion

        #region Asynchronous

        [TestMethod]
        public async Task TestSqliteConnectionMergeAllAsyncViaTableNameRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAllAsync(TableName, CreateExpandoRows("run1"), qualifiers: Field.From("Id"));
            await connection.MergeAllAsync(TableName, CreateExpandoRows("run2"), qualifiers: Field.From("Id"));

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public async Task TestSqliteConnectionMergeAsyncRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAsync(TableName, new IdentityQualifierOrder { Id = 11075, Name = "run1" });
            await connection.MergeAsync(TableName, new IdentityQualifierOrder { Id = 11075, Name = "run2" });

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public async Task TestSqliteConnectionMergeAllAsyncWithMixedRows()
        {
            // Setup
            using var connection = CreateConnection();
            await connection.InsertAsync(TableName, new IdentityQualifierOrder { Name = "seed" });
            var orders = CreateMixedRows();

            // Act
            await connection.MergeAllAsync(TableName, orders);

            // Assert
            AssertMixedRows(connection, orders);
        }

        #endregion
    }
}
