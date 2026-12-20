#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using RepoDb.Enumerations.PostgreSql;
using RepoDb.Exceptions;
using RepoDb.IntegrationTests.Setup;
using RepoDb.PostgreSql.BulkOperations.IntegrationTests.Models;

namespace RepoDb.PostgreSql.BulkOperations.IntegrationTests.Operations
{
    /// <summary>
    /// The bulk operations on tables that miss an identity column, a primary key or both.
    /// </summary>
    [TestClass]
    public class BulkTableWithoutKeyTest
    {
        #region Private Variables

        private static readonly Field[] Qualifiers = { new Field("id") };

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates the database.
        /// </summary>
        [TestInitialize]
        public void Initialize() =>
            Database.Initialize();

        /// <summary>
        /// Test: BulkInsert of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((3, "c"));

            // Act
            connection.BulkInsert("bulk_no_identity",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((3, "c"));

            // Act
            await connection.BulkInsertAsync("bulk_no_identity",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsert of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkInsert("bulk_no_identity",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkInsertAsync("bulk_no_identity",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMerge of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            connection.BulkMerge("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            await connection.BulkMergeAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMerge of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkMerge("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkMergeAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkUpdate of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"));

            // Act
            connection.BulkUpdate("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"));

            // Act
            await connection.BulkUpdateAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkUpdate of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            connection.BulkUpdate("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            await connection.BulkUpdateAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDelete of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "a"));

            // Act
            connection.BulkDelete("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of datatable on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "a"));

            // Act
            await connection.BulkDeleteAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDelete of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            connection.BulkDelete("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of entities on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            await connection.BulkDeleteAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDeleteByKey on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkDeleteByKey_WithTableWithNoIdentity()
        {
            // Setup
            using var connection = CreateTableNoIdentity();

            // Act
            connection.BulkDeleteByKey("bulk_no_identity",
                new[] { 1 });

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkDeleteByKeyAsync on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteByKeyAsync_WithTableWithNoIdentity()
        {
            // Setup
            using var connection = CreateTableNoIdentity();

            // Act
            await connection.BulkDeleteByKeyAsync("bulk_no_identity",
                new[] { 1 });

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsert of datatable that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkInsert_ReturnIdentityWithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((3, "c"));

            // Act
            connection.BulkInsert("bulk_no_identity",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of datatable that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_ReturnIdentityWithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((3, "c"));

            // Act
            await connection.BulkInsertAsync("bulk_no_identity",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsert of entities that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkInsert_ReturnIdentityWithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkInsert("bulk_no_identity",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of entities that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_ReturnIdentityWithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkInsertAsync("bulk_no_identity",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMerge of datatable that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkMerge_ReturnIdentityWithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            connection.BulkMerge("bulk_no_identity",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of datatable that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_ReturnIdentityWithTableWithNoIdentity_DataTable()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            await connection.BulkMergeAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMerge of entities that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkMerge_ReturnIdentityWithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkMerge("bulk_no_identity",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of entities that asks for the identity on a table with a primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_ReturnIdentityWithTableWithNoIdentity_Entities()
        {
            // Setup
            using var connection = CreateTableNoIdentity();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkMergeAsync("bulk_no_identity",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_identity"));
        }

        /// <summary>
        /// Test: BulkInsert of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((3, "c"));

            // Act
            connection.BulkInsert("bulk_no_primary",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((3, "c"));

            // Act
            await connection.BulkInsertAsync("bulk_no_primary",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkInsert of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkInsert("bulk_no_primary",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkInsertAsync("bulk_no_primary",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkMerge of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            connection.BulkMerge("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            await connection.BulkMergeAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkMerge of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkMerge("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkMergeAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkUpdate of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "x"));

            // Act
            connection.BulkUpdate("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "x"));

            // Act
            await connection.BulkUpdateAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkUpdate of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            connection.BulkUpdate("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            await connection.BulkUpdateAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkDelete of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "a"));

            // Act
            connection.BulkDelete("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of datatable on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoPrimary_DataTable()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = CreateTable((1, "a"));

            // Act
            await connection.BulkDeleteAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkDelete of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            connection.BulkDelete("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of entities on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoPrimary_Entities()
        {
            // Setup
            using var connection = CreateTableNoPrimary();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            await connection.BulkDeleteAsync("bulk_no_primary",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_primary"));
        }

        /// <summary>
        /// Test: BulkDeleteByKey on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public void BulkDeleteByKey_WithTableWithNoPrimary()
        {
            // Setup
            using var connection = CreateTableNoPrimary();

            // Act/Assert
            Assert.Throws<PrimaryFieldNotFoundException>(() => connection.BulkDeleteByKey("bulk_no_primary",
                new[] { 1 }));
        }

        /// <summary>
        /// Test: BulkDeleteByKeyAsync on a table with an identity column and no primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteByKeyAsync_WithTableWithNoPrimary()
        {
            // Setup
            using var connection = CreateTableNoPrimary();

            // Act/Assert
            await Assert.ThrowsAsync<PrimaryFieldNotFoundException>(() => connection.BulkDeleteByKeyAsync("bulk_no_primary",
                new[] { 1 }));
        }

        /// <summary>
        /// Test: BulkInsert of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((3, "c"));

            // Act
            connection.BulkInsert("bulk_no_key",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((3, "c"));

            // Act
            await connection.BulkInsertAsync("bulk_no_key",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsert of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkInsert("bulk_no_key",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkInsertAsync("bulk_no_key",
                data);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMerge of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            connection.BulkMerge("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            await connection.BulkMergeAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMerge of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkMerge("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkMergeAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkUpdate of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act
            connection.BulkUpdate("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act
            await connection.BulkUpdateAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkUpdate of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            connection.BulkUpdate("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkUpdateAsync of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" }
            };

            // Act
            await connection.BulkUpdateAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("1x,2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkDelete of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "a"));

            // Act
            connection.BulkDelete("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of datatable on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "a"));

            // Act
            await connection.BulkDeleteAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkDelete of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            connection.BulkDelete("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkDeleteAsync of entities on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "a" }
            };

            // Act
            await connection.BulkDeleteAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers);

            // Assert
            Assert.AreEqual("2b",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkDeleteByKey on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkDeleteByKey_WithTableWithNoKey()
        {
            // Setup
            using var connection = CreateTableNoKey();

            // Act/Assert
            Assert.Throws<PrimaryFieldNotFoundException>(() => connection.BulkDeleteByKey("bulk_no_key",
                new[] { 1 }));
        }

        /// <summary>
        /// Test: BulkDeleteByKeyAsync on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteByKeyAsync_WithTableWithNoKey()
        {
            // Setup
            using var connection = CreateTableNoKey();

            // Act/Assert
            await Assert.ThrowsAsync<PrimaryFieldNotFoundException>(() => connection.BulkDeleteByKeyAsync("bulk_no_key",
                new[] { 1 }));
        }

        /// <summary>
        /// Test: BulkInsert of datatable that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_ReturnIdentityWithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((3, "c"));

            // Act
            connection.BulkInsert("bulk_no_key",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of datatable that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_ReturnIdentityWithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((3, "c"));

            // Act
            await connection.BulkInsertAsync("bulk_no_key",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsert of entities that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkInsert_ReturnIdentityWithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkInsert("bulk_no_key",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkInsertAsync of entities that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_ReturnIdentityWithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkInsertAsync("bulk_no_key",
                data,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1a,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMerge of datatable that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_ReturnIdentityWithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            connection.BulkMerge("bulk_no_key",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of datatable that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_ReturnIdentityWithTableWithNoKey_DataTable()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"), (3, "c"));

            // Act
            await connection.BulkMergeAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMerge of entities that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public void BulkMerge_ReturnIdentityWithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            connection.BulkMerge("bulk_no_key",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMergeAsync of entities that asks for the identity on a table with neither an identity column nor a primary key.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_ReturnIdentityWithTableWithNoKey_Entities()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = new[]
            {
                new KeylessItem { Id = 1, Name = "x" },
                new KeylessItem { Id = 3, Name = "c" }
            };

            // Act
            await connection.BulkMergeAsync("bulk_no_key",
                data,
                qualifiers: Qualifiers,
                identityBehavior: PostgreSqlBulkImportIdentityBehavior.ReturnIdentity);

            // Assert
            Assert.AreEqual("1x,2b,3c",
                Read(connection,
                    "bulk_no_key"));
        }

        /// <summary>
        /// Test: BulkMerge without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkMerge_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            Assert.ThrowsExactly<InvalidOperationException>(() =>
                connection.BulkMerge("bulk_no_key",
                    data));
        }

        /// <summary>
        /// Test: BulkMergeAsync without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkMergeAsync_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
                connection.BulkMergeAsync("bulk_no_key",
                    data));
        }

        /// <summary>
        /// Test: BulkUpdate without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkUpdate_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            Assert.ThrowsExactly<InvalidOperationException>(() =>
                connection.BulkUpdate("bulk_no_key",
                    data));
        }

        /// <summary>
        /// Test: BulkUpdateAsync without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkUpdateAsync_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
                connection.BulkUpdateAsync("bulk_no_key",
                    data));
        }

        /// <summary>
        /// Test: BulkDelete without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public void BulkDelete_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            Assert.ThrowsExactly<InvalidOperationException>(() =>
                connection.BulkDelete("bulk_no_key",
                    data));
        }

        /// <summary>
        /// Test: BulkDeleteAsync without qualifiers on a table with no primary key and no identity column.
        /// </summary>
        [TestMethod]
        public async Task BulkDeleteAsync_WithTableWithNoKeyAndNoQualifiers()
        {
            // Setup
            using var connection = CreateTableNoKey();
            var data = CreateTable((1, "x"));

            // Act/Assert
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
                connection.BulkDeleteAsync("bulk_no_key",
                    data));
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Creates and seeds the table with a primary key and no identity column.
        /// </summary>
        /// <returns>The open connection.</returns>
        private static NpgsqlConnection CreateTableNoIdentity() =>
            CreateTable("bulk_no_identity",
                "id INT PRIMARY KEY");

        /// <summary>
        /// Creates and seeds the table with an identity column and no primary key.
        /// </summary>
        /// <returns>The open connection.</returns>
        private static NpgsqlConnection CreateTableNoPrimary() =>
            CreateTable("bulk_no_primary",
                "id INT GENERATED BY DEFAULT AS IDENTITY");

        /// <summary>
        /// Creates and seeds the table with neither an identity column nor a primary key.
        /// </summary>
        /// <returns>The open connection.</returns>
        private static NpgsqlConnection CreateTableNoKey() =>
            CreateTable("bulk_no_key",
                "id INT");

        /// <summary>
        /// Creates and seeds a table.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="idColumn">The definition of the id column.</param>
        /// <returns>The open connection.</returns>
        private static NpgsqlConnection CreateTable(string tableName,
            string idColumn)
        {
            var connection = (NpgsqlConnection)new NpgsqlConnection(Database.ConnectionString).EnsureOpen();
            connection.ExecuteNonQuery($"DROP TABLE IF EXISTS {tableName}; CREATE TABLE {tableName} ({idColumn}, name VARCHAR(20)); INSERT INTO {tableName} (id, name) VALUES (1, 'a'), (2, 'b');");
            return connection;
        }

        /// <summary>
        /// Creates the data table of the rows.
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <returns>The data table.</returns>
        private static DataTable CreateTable(params (int Id, string Name)[] rows)
        {
            var table = new DataTable();
            table.Columns.Add("id",
                typeof(int));
            table.Columns.Add("name",
                typeof(string));
            foreach (var row in rows)
            {
                table.Rows.Add(row.Id,
                    row.Name);
            }

            return table;
        }

        /// <summary>
        /// Reads the rows of the table as text.
        /// </summary>
        /// <param name="connection">The connection.</param>
        /// <param name="tableName">The name of the table.</param>
        /// <returns>The rows, ordered by id.</returns>
        private static string Read(NpgsqlConnection connection,
            string tableName) =>
            connection.ExecuteScalar<string>($"SELECT string_agg(id || name, ',' ORDER BY id) FROM {tableName};");

        #endregion
    }
}
