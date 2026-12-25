#region Copyright Attributions

// Copyright (c) 2026 Marvin Chinchilla.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using RepoDb.IntegrationTests.Setup;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace RepoDb.PostgreSql.BulkOperations.IntegrationTests
{
    /// <summary>
    /// Tests for the cache of the compiled functions that write an entity into the binary importer.
    /// </summary>
    [TestClass]
    public class BinaryImportWriterCacheTest
    {
        private const string TableName = "BulkOperationIdentityTable";

        [TestInitialize]
        public void Initialize()
        {
            Database.Initialize();
            Cleanup();
        }

        [TestCleanup]
        public void Cleanup()
        {
            Database.Cleanup();
        }

        #region SubClasses

        // Every test has its own model, as the cache is static and is per entity type.

        private class RepeatedModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        private class RepeatedAsyncModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        private class ConcurrentModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        private class ConcurrentAsyncModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        private class FirstModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        private class SecondModel
        {
            public int? ColumnInteger { get; set; }
            public string ColumnText { get; set; }
        }

        #endregion

        #region Helpers

        private static NpgsqlConnection GetConnection() =>
            (NpgsqlConnection)(new NpgsqlConnection(Database.ConnectionString).EnsureOpen());

        /// <summary>
        /// Returns the number of the functions compiled for the entity type. The cache is private.
        /// </summary>
        private static int GetCompiledCount<TEntity>(string cacheName)
            where TEntity : class
        {
            var cacheType = typeof(PostgreSqlBulkInsertMapItem).Assembly
                .GetType("RepoDb.PostgreSql.BulkOperations.Compiler", true)
                .GetNestedTypes(BindingFlags.NonPublic)
                .Single(type => type.Name.StartsWith(cacheName, System.StringComparison.Ordinal))
                .MakeGenericType(typeof(TEntity));
            var cache = cacheType
                .GetField("cache", BindingFlags.NonPublic | BindingFlags.Static)
                .GetValue(null);

            return ((ICollection)cache).Count;
        }

        private static void AssertRows(params string[] expected)
        {
            using var connection = GetConnection();
            var actual = connection
                .ExecuteQuery<string>("SELECT \"ColumnText\" || ':' || \"ColumnInteger\" FROM \"BulkOperationIdentityTable\";")
                .OrderBy(value => value, System.StringComparer.Ordinal)
                .ToArray();

            CollectionAssert.AreEqual(expected.OrderBy(value => value, System.StringComparer.Ordinal).ToArray(), actual);
        }

        #endregion

        #region Sync

        [TestMethod]
        public void TestBulkInsertCompilesTheWriterOnce()
        {
            using (var connection = GetConnection())
            {
                // Act
                for (var i = 0; i < 10; i++)
                {
                    connection.BulkInsert(TableName, new[] { new RepeatedModel { ColumnInteger = i, ColumnText = "A" } });
                }
            }

            // Assert
            Assert.AreEqual(1, GetCompiledCount<RepeatedModel>("GetNpgsqlBinaryImporterWriteFuncCache"));
            AssertRows(Enumerable.Range(0, 10).Select(i => string.Concat("A:", i)).ToArray());
        }

        [TestMethod]
        public void TestBulkInsertForDifferentRuntimeTypesOfTheSameEntityType()
        {
            using (var connection = GetConnection())
            {
                // Act
                connection.BulkInsert<object>(TableName, new object[] { new FirstModel { ColumnInteger = 1, ColumnText = "First" } });
                connection.BulkInsert<object>(TableName, new object[] { new SecondModel { ColumnInteger = 2, ColumnText = "Second" } });
            }

            // Assert
            AssertRows("First:1", "Second:2");
        }

        [TestMethod]
        public async Task TestBulkInsertForConcurrentFirstCalls()
        {
            // Act
            await Task.WhenAll(Enumerable.Range(0, 16).Select(i => Task.Run(() =>
            {
                using var connection = GetConnection();
                connection.BulkInsert(TableName, new[] { new ConcurrentModel { ColumnInteger = i, ColumnText = "A" } });
            })));

            // Assert
            Assert.AreEqual(1, GetCompiledCount<ConcurrentModel>("GetNpgsqlBinaryImporterWriteFuncCache"));
            AssertRows(Enumerable.Range(0, 16).Select(i => string.Concat("A:", i)).ToArray());
        }

        #endregion

        #region Async

        [TestMethod]
        public async Task TestBulkInsertAsyncCompilesTheWriterOnce()
        {
            using (var connection = GetConnection())
            {
                // Act
                for (var i = 0; i < 10; i++)
                {
                    await connection.BulkInsertAsync(TableName, new[] { new RepeatedAsyncModel { ColumnInteger = i, ColumnText = "A" } });
                }
            }

            // Assert
            Assert.AreEqual(1, GetCompiledCount<RepeatedAsyncModel>("GetNpgsqlBinaryImporterWriteAsyncFuncCache"));
            AssertRows(Enumerable.Range(0, 10).Select(i => string.Concat("A:", i)).ToArray());
        }

        [TestMethod]
        public async Task TestBulkInsertAsyncForDifferentRuntimeTypesOfTheSameEntityType()
        {
            using (var connection = GetConnection())
            {
                // Act
                await connection.BulkInsertAsync<object>(TableName, new object[] { new FirstModel { ColumnInteger = 1, ColumnText = "First" } });
                await connection.BulkInsertAsync<object>(TableName, new object[] { new SecondModel { ColumnInteger = 2, ColumnText = "Second" } });
            }

            // Assert
            AssertRows("First:1", "Second:2");
        }

        [TestMethod]
        public async Task TestBulkInsertAsyncForConcurrentFirstCalls()
        {
            // Act
            await Task.WhenAll(Enumerable.Range(0, 16).Select(i => Task.Run(async () =>
            {
                using var connection = GetConnection();
                await connection.BulkInsertAsync(TableName, new[] { new ConcurrentAsyncModel { ColumnInteger = i, ColumnText = "A" } });
            })));

            // Assert
            Assert.AreEqual(1, GetCompiledCount<ConcurrentAsyncModel>("GetNpgsqlBinaryImporterWriteAsyncFuncCache"));
            AssertRows(Enumerable.Range(0, 16).Select(i => string.Concat("A:", i)).ToArray());
        }

        #endregion
    }
}
