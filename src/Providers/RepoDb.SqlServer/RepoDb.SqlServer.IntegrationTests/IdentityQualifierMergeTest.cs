#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.SqlServer.IntegrationTests.Setup;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.SqlServer.IntegrationTests
{
    /// <summary>
    /// Verifies that 'Merge' and 'MergeAll' keep the identity value of a new row when the identity column is a qualifier.
    /// </summary>
    [TestClass]
    public class IdentityQualifierMergeTest
    {
        private const string TableName = "IdentityQualifierOrder";

        public class Order
        {
            public int OrderID { get; set; }
            public string Name { get; set; }
        }

        #region Private Methods

        private static SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(Database.ConnectionString);
            connection.EnsureOpen();
            connection.ExecuteNonQuery($"DROP TABLE IF EXISTS [{TableName}]; CREATE TABLE [{TableName}] ([OrderID] INT IDENTITY(1,1) PRIMARY KEY, [Name] NVARCHAR(10));");
            return connection;
        }

        private static string[] ReadRows(SqlConnection connection) =>
            connection.ExecuteQuery<Order>($"SELECT [OrderID], [Name] FROM [{TableName}] ORDER BY [OrderID]")
                .Select(order => $"{order.OrderID}:{order.Name}")
                .ToArray();

        private static object[] CreateExpandoRows(string name)
        {
            dynamic row = new ExpandoObject();
            row.OrderID = 11075;
            row.Name = name;
            return new object[] { row };
        }

        // Row 1 is matched, rows 50 and 60 are new with a value, the rows with 0 are new without a value
        private static List<Order> CreateMixedRows() =>
            new List<Order>
            {
                new Order { OrderID = 0, Name = "gen-a" },
                new Order { OrderID = 50, Name = "value-a" },
                new Order { OrderID = 1, Name = "matched" },
                new Order { OrderID = 0, Name = "gen-b" },
                new Order { OrderID = 60, Name = "value-b" }
            };

        private static void AssertMixedRows(SqlConnection connection,
            List<Order> orders)
        {
            var rows = connection.ExecuteQuery<Order>($"SELECT [OrderID], [Name] FROM [{TableName}]").ToList();

            Assert.AreEqual(orders.Count, rows.Count);
            Assert.AreEqual(1, orders.Single(order => order.Name == "matched").OrderID);
            Assert.AreEqual(50, orders.Single(order => order.Name == "value-a").OrderID);
            Assert.AreEqual(60, orders.Single(order => order.Name == "value-b").OrderID);

            foreach (var order in orders)
            {
                Assert.AreNotEqual(0, order.OrderID);
                Assert.AreEqual(order.Name, rows.Single(row => row.OrderID == order.OrderID).Name);
            }
        }

        #endregion

        #region Initialize

        [TestInitialize]
        public void Initialize()
        {
            Database.Initialize();
        }

        [TestCleanup]
        public void Cleanup()
        {
            using var connection = new SqlConnection(Database.ConnectionString);
            connection.ExecuteNonQuery($"DROP TABLE IF EXISTS [{TableName}]");
        }

        #endregion

        #region Synchronous

        [TestMethod]
        public void TestSqlConnectionMergeAllViaTableNameRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.MergeAll(TableName, CreateExpandoRows("run1"), qualifiers: Field.From("OrderID"));
            connection.MergeAll(TableName, CreateExpandoRows("run2"), qualifiers: Field.From("OrderID"));

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestSqlConnectionMergeRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var first = connection.Merge<Order, int>(TableName, new Order { OrderID = 11075, Name = "run1" });
            var second = connection.Merge<Order, int>(TableName, new Order { OrderID = 11075, Name = "run2" });

            // Assert
            Assert.AreEqual(11075, first);
            Assert.AreEqual(11075, second);
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestSqlConnectionMergeWithoutIdentityValueGeneratesIt()
        {
            // Setup
            using var connection = CreateConnection();
            var order = new Order { OrderID = 0, Name = "new" };

            // Act
            connection.Merge(TableName, order);

            // Assert
            Assert.AreEqual(1, order.OrderID);
            CollectionAssert.AreEqual(new[] { "1:new" }, ReadRows(connection));
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        [DataRow(10)]
        public void TestSqlConnectionMergeAllWithMixedRows(int batchSize)
        {
            // Setup
            using var connection = CreateConnection();
            connection.Insert(TableName, new Order { Name = "seed" });
            var orders = CreateMixedRows();

            // Act
            connection.MergeAll(TableName, orders, batchSize: batchSize);

            // Assert
            AssertMixedRows(connection, orders);
        }

        [TestMethod]
        public void TestSqlConnectionMergeViaNaturalKeyKeepsGeneratedIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Merge(TableName, new Order { OrderID = 11075, Name = "natural" }, qualifiers: Field.From("Name"));

            // Assert
            CollectionAssert.AreEqual(new[] { "1:natural" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestSqlConnectionFailedMergeLeavesIdentityInsertOff()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            Assert.ThrowsExactly<SqlException>(() =>
                connection.Merge(TableName, new Order { OrderID = 5, Name = "far too long for the column" }));

            // Assert
            var exception = Assert.ThrowsExactly<SqlException>(() =>
                connection.ExecuteNonQuery($"INSERT INTO [{TableName}] ([OrderID], [Name]) VALUES (6, 'x')"));
            StringAssert.Contains(exception.Message, "IDENTITY_INSERT is set to OFF");
        }

        [TestMethod]
        public void TestSqlConnectionMergeOfExistingRowDoesNotRequireAlterPermission()
        {
            // Setup
            using var connection = CreateConnection();
            connection.Insert(TableName, new Order { Name = "seed" });
            connection.ExecuteNonQuery($@"IF USER_ID('IdentityQualifierUser') IS NULL CREATE USER [IdentityQualifierUser] WITHOUT LOGIN;
                GRANT SELECT, INSERT, UPDATE ON [{TableName}] TO [IdentityQualifierUser];");
            connection.ExecuteNonQuery("EXECUTE AS USER = 'IdentityQualifierUser'");

            try
            {
                // Act
                connection.Merge(TableName, new Order { OrderID = 1, Name = "updated" });
            }
            finally
            {
                connection.ExecuteNonQuery("REVERT; DROP USER [IdentityQualifierUser];");
            }

            // Assert
            CollectionAssert.AreEqual(new[] { "1:updated" }, ReadRows(connection));
        }

        #endregion

        #region Asynchronous

        [TestMethod]
        public async Task TestSqlConnectionMergeAllAsyncViaTableNameRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAllAsync(TableName, CreateExpandoRows("run1"), qualifiers: Field.From("OrderID"));
            await connection.MergeAllAsync(TableName, CreateExpandoRows("run2"), qualifiers: Field.From("OrderID"));

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        public async Task TestSqlConnectionMergeAsyncRepeatedKeepsIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAsync(TableName, new Order { OrderID = 11075, Name = "run1" });
            await connection.MergeAsync(TableName, new Order { OrderID = 11075, Name = "run2" });

            // Assert
            CollectionAssert.AreEqual(new[] { "11075:run2" }, ReadRows(connection));
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        [DataRow(10)]
        public async Task TestSqlConnectionMergeAllAsyncWithMixedRows(int batchSize)
        {
            // Setup
            using var connection = CreateConnection();
            await connection.InsertAsync(TableName, new Order { Name = "seed" });
            var orders = CreateMixedRows();

            // Act
            await connection.MergeAllAsync(TableName, orders, batchSize: batchSize);

            // Assert
            AssertMixedRows(connection, orders);
        }

        #endregion
    }
}
