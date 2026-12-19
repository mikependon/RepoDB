#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Types;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Enumerations;
using RepoDb.SqlServer.IntegrationTests.Models;
using RepoDb.SqlServer.IntegrationTests.Setup;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.SqlServer.IntegrationTests
{
    /// <summary>
    /// Verifies that a <see cref="SqlHierarchyId"/> value can be used against a <c>hierarchyid</c> primary key.
    /// </summary>
    [TestClass]
    public class HierarchyIdTest
    {
        private const string TableName = "[dbo].[HierarchyIdSample]";

        #region Private Methods

        private static SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(Database.ConnectionString);
            connection.EnsureOpen();
            DropTable(connection);
            connection.ExecuteNonQuery(@"CREATE TABLE [dbo].[HierarchyIdSample] ([Node] HIERARCHYID NOT NULL PRIMARY KEY, [Name] NVARCHAR(100) NULL);
                INSERT INTO [dbo].[HierarchyIdSample] ([Node], [Name]) VALUES ('/1/', 'First'), ('/1/1/', 'Child'), ('/2/', 'Second'), ('/3/', 'Third');");
            return connection;
        }

        private static void DropTable(SqlConnection connection) =>
            connection.ExecuteNonQuery("DROP TABLE IF EXISTS [dbo].[HierarchyIdSample]");

        private static SqlHierarchyId Node(string path) => SqlHierarchyId.Parse(path);

        private static string[] ReadNames(SqlConnection connection) =>
            connection.ExecuteQuery<string>("SELECT [Name] FROM [dbo].[HierarchyIdSample] ORDER BY [Node]").ToArray();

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
            DropTable(connection);
        }

        #endregion

        #region Synchronous

        [TestMethod]
        public void TestSqlConnectionHierarchyIdQueryViaTableNameAndQueryField()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query(TableName, new QueryField("Node", Operation.Equal, Node("/1/1/")), top: 2);

            // Assert
            Assert.AreEqual("Child", (string)result.Single().Name);
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdQueryViaQueryField()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            Assert.AreEqual("Child", result.Single().Name);
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdQueryViaAnonymousObject()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query<HierarchyIdEntity>(new { Node = Node("/1/1/") });

            // Assert
            Assert.AreEqual("Child", result.Single().Name);
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdQueryViaInOperation()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query<HierarchyIdEntity>(new QueryField("Node", Operation.In, new[] { Node("/1/"), Node("/2/") }));

            // Assert
            CollectionAssert.AreEquivalent(new[] { "First", "Second" }, result.Select(e => e.Name).ToArray());
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdQueryViaBetweenOperation()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query<HierarchyIdEntity>(new QueryField("Node", Operation.Between, new[] { Node("/1/"), Node("/2/") }));

            // Assert
            CollectionAssert.AreEquivalent(new[] { "First", "Child", "Second" }, result.Select(e => e.Name).ToArray());
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdExists()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Exists<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdDelete()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Delete<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdUpdate()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Update(new HierarchyIdEntity { Node = Node("/1/1/"), Name = "Changed" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Changed", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdInsert()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Insert(new HierarchyIdEntity { Node = Node("/4/"), Name = "Fourth" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Child", "Second", "Third", "Fourth" }, ReadNames(connection));
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdMergeOfExistingRow()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Merge(new HierarchyIdEntity { Node = Node("/1/1/"), Name = "Merged" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Merged", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdMergeOfNewRow()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Merge(new HierarchyIdEntity { Node = Node("/4/"), Name = "Fourth" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Child", "Second", "Third", "Fourth" }, ReadNames(connection));
        }

        #endregion

        #region Asynchronous

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdQueryViaTableNameAndQueryFieldAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.QueryAsync(TableName, new QueryField("Node", Operation.Equal, Node("/1/1/")), top: 2);

            // Assert
            Assert.AreEqual("Child", (string)result.Single().Name);
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdQueryViaQueryFieldAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.QueryAsync<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            Assert.AreEqual("Child", result.Single().Name);
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdQueryViaAnonymousObjectAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.QueryAsync<HierarchyIdEntity>(new { Node = Node("/1/1/") });

            // Assert
            Assert.AreEqual("Child", result.Single().Name);
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdQueryViaInOperationAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.QueryAsync<HierarchyIdEntity>(new QueryField("Node", Operation.In, new[] { Node("/1/"), Node("/2/") }));

            // Assert
            CollectionAssert.AreEquivalent(new[] { "First", "Second" }, result.Select(e => e.Name).ToArray());
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdQueryViaBetweenOperationAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.QueryAsync<HierarchyIdEntity>(new QueryField("Node", Operation.Between, new[] { Node("/1/"), Node("/2/") }));

            // Assert
            CollectionAssert.AreEquivalent(new[] { "First", "Child", "Second" }, result.Select(e => e.Name).ToArray());
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdExistsAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = await connection.ExistsAsync<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdDeleteAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.DeleteAsync<HierarchyIdEntity>(new QueryField("Node", Node("/1/1/")));

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdUpdateAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.UpdateAsync(new HierarchyIdEntity { Node = Node("/1/1/"), Name = "Changed" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Changed", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdInsertAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.InsertAsync(new HierarchyIdEntity { Node = Node("/4/"), Name = "Fourth" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Child", "Second", "Third", "Fourth" }, ReadNames(connection));
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdMergeOfExistingRowAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAsync(new HierarchyIdEntity { Node = Node("/1/1/"), Name = "Merged" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Merged", "Second", "Third" }, ReadNames(connection));
        }

        [TestMethod]
        public async Task TestSqlConnectionHierarchyIdMergeOfNewRowAsync()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            await connection.MergeAsync(new HierarchyIdEntity { Node = Node("/4/"), Name = "Fourth" });

            // Assert
            CollectionAssert.AreEqual(new[] { "First", "Child", "Second", "Third", "Fourth" }, ReadNames(connection));
        }

        #endregion
    }
}
