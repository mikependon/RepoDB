#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Exceptions;
using RepoDb.Sqlite.Microsoft.IntegrationTests.Models;
using RepoDb.Sqlite.Microsoft.IntegrationTests.Setup;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.Sqlite.Microsoft.IntegrationTests.Operations.MDS
{
    /// <summary>
    /// Covers GHSA-jh44-px84-vfc5: a field name that comes from an untrusted input must never change the generated SQL.
    /// </summary>
    [TestClass]
    public class WhereFieldInjectionTest
    {
        private const string Payload = "ColumnInt] IS NOT NULL OR 1=1 OR [ColumnInt";

        [TestInitialize]
        public void Initialize()
        {
            Database.Initialize();
            Database.Cleanup();
        }

        [TestCleanup]
        public void Cleanup()
        {
            Database.Cleanup();
        }

        [TestMethod]
        public void ThrowExceptionOnQueryWithInjectedFieldName()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            Database.CreateMdsCompleteTables(10, connection);

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                connection.Query<MdsCompleteTable>(new[] { new QueryField(Payload, 1) }).ToList());
        }

        [TestMethod]
        public async Task ThrowExceptionOnQueryAsyncWithInjectedFieldName()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            Database.CreateMdsCompleteTables(10, connection);

            // Act
            await Assert.ThrowsExactlyAsync<MissingFieldsException>(async () =>
                await connection.QueryAsync<MdsCompleteTable>(new[] { new QueryField(Payload, 1) }));
        }

        [TestMethod]
        public void ThrowExceptionOnDeleteWithInjectedFieldNameAndKeepTheRows()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            var tables = Database.CreateMdsCompleteTables(10, connection);

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                connection.Delete<MdsCompleteTable>(new[] { new QueryField(Payload, 1) }));

            // Assert
            Assert.AreEqual(tables.Count(), connection.CountAll<MdsCompleteTable>());
        }

        [TestMethod]
        public void ThrowExceptionOnCountWithInjectedFieldName()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            Database.CreateMdsCompleteTables(10, connection);

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                connection.Count<MdsCompleteTable>(new[] { new QueryField(Payload, 1) }));
        }

        [TestMethod]
        public void TestQueryWithValidFieldName()
        {
            using var connection = new SqliteConnection(Database.ConnectionString);
            var tables = Database.CreateMdsCompleteTables(10, connection);
            var id = tables.First().Id;

            // Act
            var result = connection.Query<MdsCompleteTable>(new[] { new QueryField("Id", id) }).ToList();

            // Assert
            Assert.AreEqual(1, result.Count);
        }
    }
}
