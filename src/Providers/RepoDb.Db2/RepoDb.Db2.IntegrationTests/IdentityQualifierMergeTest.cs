#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using IBM.Data.Db2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Db2.IntegrationTests.Setup;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.Db2.IntegrationTests
{
    /// <summary>
    /// Verifies that 'Merge' and 'MergeAll' keep the identity value of a new row when the identity column is a qualifier.
    /// </summary>
    [TestClass]
    public class IdentityQualifierMergeTest
    {
        private const string TableName = "IdentityQualifierOrder";
        private const string AlwaysTableName = "IdentityQualifierAlwaysOrder";

        public class IdentityQualifierOrder
        {
            public long Id { get; set; }
            public string Name { get; set; }
            public string Note { get; set; }
        }

        #region Private Methods

        private static DB2Connection CreateConnection(string generation = "BY DEFAULT", string tableName = TableName)
        {
            var connection = new DB2Connection(Database.ConnectionString);
            connection.Open();
            DropTable(connection, tableName);
            connection.ExecuteNonQuery($@"CREATE TABLE ""{tableName}"" (""Id"" INTEGER GENERATED {generation} AS IDENTITY NOT NULL PRIMARY KEY, ""Name"" VARCHAR(10), ""Note"" VARCHAR(10))");
            return connection;
        }

        private static void DropTable(DB2Connection connection, string tableName = TableName) =>
            connection.ExecuteNonQuery($@"BEGIN DECLARE CONTINUE HANDLER FOR SQLSTATE '42704' BEGIN END; EXECUTE IMMEDIATE 'DROP TABLE ""{tableName}""'; END");

        private static string[] ReadRows(DB2Connection connection, string tableName = TableName) =>
            connection.ExecuteQuery<IdentityQualifierOrder>($@"SELECT ""Id"", ""Name"" FROM ""{tableName}"" ORDER BY ""Id""")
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

        private static void AssertMixedRows(DB2Connection connection,
            List<IdentityQualifierOrder> orders)
        {
            var rows = connection.ExecuteQuery<IdentityQualifierOrder>($@"SELECT ""Id"", ""Name"" FROM ""{TableName}""").ToList();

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

        [TestCleanup]
        public void Cleanup()
        {
            using var connection = new DB2Connection(Database.ConnectionString);
            DropTable(connection);
            DropTable(connection, AlwaysTableName);
        }

        #endregion

        #region Synchronous

        [TestMethod]
        public void TestDB2ConnectionMergeAllViaTableNameRepeatedKeepsIdentity()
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
        public void TestDB2ConnectionMergeRepeatedKeepsIdentity()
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
        public void TestDB2ConnectionMergeAllWithMixedRows()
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
        public void TestDB2ConnectionMergeViaNaturalKeyKeepsGeneratedIdentity()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Merge(TableName, new IdentityQualifierOrder { Id = 11075, Name = "natural" }, qualifiers: Field.From("Name"));

            // Assert
            CollectionAssert.AreEqual(new[] { "1:natural" }, ReadRows(connection));
        }

        [TestMethod]
        public void TestDb2ConnectionMergeViaGeneratedAlwaysIdentity()
        {
            // Setup
            using var connection = CreateConnection("ALWAYS", AlwaysTableName);
            connection.Merge(AlwaysTableName, new IdentityQualifierOrder { Id = 0, Name = "new" });

            // Act
            connection.Merge(AlwaysTableName, new IdentityQualifierOrder { Id = 1, Name = "updated" });

            // Assert
            Assert.ThrowsExactly<DB2Exception>(() =>
                connection.Merge(AlwaysTableName, new IdentityQualifierOrder { Id = 5, Name = "explicit" }));
            CollectionAssert.AreEqual(new[] { "1:updated" }, ReadRows(connection, AlwaysTableName));
        }

        #endregion

        #region Asynchronous

        [TestMethod]
        public async Task TestDB2ConnectionMergeAllAsyncViaTableNameRepeatedKeepsIdentity()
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
        public async Task TestDB2ConnectionMergeAsyncRepeatedKeepsIdentity()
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
        public async Task TestDB2ConnectionMergeAllAsyncWithMixedRows()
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
