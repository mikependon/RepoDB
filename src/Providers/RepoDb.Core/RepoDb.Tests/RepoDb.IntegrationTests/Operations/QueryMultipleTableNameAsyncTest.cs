#region Copyright Attributions

// Copyright (c) 2020 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Enumerations;
using RepoDb.IntegrationTests.Setup;
using System.Linq;
using System.Threading.Tasks;

namespace RepoDb.IntegrationTests.Operations
{
    [TestClass]
    public class QueryMultipleTableNameAsyncTest
    {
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

        #region T2 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    top1: 1,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { result.Item1.Count(), result.Item2.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        #endregion

        #region T2 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { result.Item1.Count(), result.Item2.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        #endregion

        #region T2 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { result.Item1.Count(), result.Item2.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        #endregion

        #region T2 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { result.Item1.Count(), result.Item2.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        #endregion

        #region T2 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { result.Item1.Count(), result.Item2.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT2QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2) });
            }
        }

        #endregion

        #region T3 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    top1: 1,
                    top2: 2,
                    top3: 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        what3: new { ColumnInt = 3 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        #endregion

        #region T3 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2,
                    top3: 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: item => item.ColumnInt == 3,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        #endregion

        #region T3 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2,
                    top3: 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryField("ColumnInt", 3),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        #endregion

        #region T3 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2,
                    top3: 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new[] { new QueryField("ColumnInt", 3) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        #endregion

        #region T3 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2,
                    top3: 3);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT3QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3) });
            }
        }

        #endregion

        #region T4 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        what3: new { ColumnInt = 3 },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        what4: new { ColumnInt = 4 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        #endregion

        #region T4 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: item => item.ColumnInt == 3,
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: item => item.ColumnInt == 4,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        #endregion

        #region T4 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryField("ColumnInt", 3),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryField("ColumnInt", 4),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        #endregion

        #region T4 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new[] { new QueryField("ColumnInt", 3) },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new[] { new QueryField("ColumnInt", 4) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        #endregion

        #region T4 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT4QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4) });
            }
        }

        #endregion

        #region T5 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        what3: new { ColumnInt = 3 },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        what4: new { ColumnInt = 4 },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        what5: new { ColumnInt = 5 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        #endregion

        #region T5 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: item => item.ColumnInt == 3,
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: item => item.ColumnInt == 4,
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: item => item.ColumnInt == 5,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        #endregion

        #region T5 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryField("ColumnInt", 3),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryField("ColumnInt", 4),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryField("ColumnInt", 5),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        #endregion

        #region T5 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new[] { new QueryField("ColumnInt", 3) },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new[] { new QueryField("ColumnInt", 4) },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new[] { new QueryField("ColumnInt", 5) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        #endregion

        #region T5 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT5QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5) });
            }
        }

        #endregion

        #region T6 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        what3: new { ColumnInt = 3 },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        what4: new { ColumnInt = 4 },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        what5: new { ColumnInt = 5 },
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        what6: new { ColumnInt = 6 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        #endregion

        #region T6 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: item => item.ColumnInt == 3,
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: item => item.ColumnInt == 4,
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: item => item.ColumnInt == 5,
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: item => item.ColumnInt == 6,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        #endregion

        #region T6 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryField("ColumnInt", 3),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryField("ColumnInt", 4),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryField("ColumnInt", 5),
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new QueryField("ColumnInt", 6),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        #endregion

        #region T6 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new[] { new QueryField("ColumnInt", 3) },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new[] { new QueryField("ColumnInt", 4) },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new[] { new QueryField("ColumnInt", 5) },
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new[] { new QueryField("ColumnInt", 6) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        #endregion

        #region T6 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT6QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6) });
            }
        }

        #endregion

        #region T7 - What

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnBit = true },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6,
                    top7: 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count(), result.Item7.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1,
                    top7: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnBit = true },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"),
                    fields7: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item7.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)",
                    hints7: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        what1: new { ColumnInt = 1 },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        what2: new { ColumnInt = 2 },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        what3: new { ColumnInt = 3 },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        what4: new { ColumnInt = 4 },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        what5: new { ColumnInt = 5 },
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        what6: new { ColumnInt = 6 },
                        tableName7: QueryMultipleTableNameSupport.TableName,
                        what7: new { ColumnInt = 7 },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6",
                    cacheKey7: "CacheKey7");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnInt = 3 },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnInt = 4 },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnInt = 5 },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnInt = 6 },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnInt = 7 },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2,
                    top7: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7WhatWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnBit = true },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnBit = true },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    what3: new { ColumnBit = true },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    what4: new { ColumnBit = true },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    what5: new { ColumnBit = true },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    what6: new { ColumnBit = true },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    what7: new { ColumnBit = true },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        #endregion

        #region T7 - Expression

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnBit == true,
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6,
                    top7: 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count(), result.Item7.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1,
                    top7: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnBit == true,
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"),
                    fields7: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item7.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7,
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)",
                    hints7: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: item => item.ColumnInt == 1,
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: item => item.ColumnInt == 2,
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: item => item.ColumnInt == 3,
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: item => item.ColumnInt == 4,
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: item => item.ColumnInt == 5,
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: item => item.ColumnInt == 6,
                        tableName7: QueryMultipleTableNameSupport.TableName,
                        where7: item => item.ColumnInt == 7,
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7,
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7,
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7,
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6",
                    cacheKey7: "CacheKey7");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnInt == 3,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnInt == 4,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnInt == 5,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnInt == 6,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnInt == 7,
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2,
                    top7: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7ExpressionWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnBit == true,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnBit == true,
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: item => item.ColumnBit == true,
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: item => item.ColumnBit == true,
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: item => item.ColumnBit == true,
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: item => item.ColumnBit == true,
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: item => item.ColumnBit == true,
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        #endregion

        #region T7 - QueryField

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnBit", true),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6,
                    top7: 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count(), result.Item7.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1,
                    top7: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnBit", true),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"),
                    fields7: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item7.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)",
                    hints7: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryField("ColumnInt", 1),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryField("ColumnInt", 2),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryField("ColumnInt", 3),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryField("ColumnInt", 4),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryField("ColumnInt", 5),
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new QueryField("ColumnInt", 6),
                        tableName7: QueryMultipleTableNameSupport.TableName,
                        where7: new QueryField("ColumnInt", 7),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6",
                    cacheKey7: "CacheKey7");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnInt", 3),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnInt", 4),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnInt", 5),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnInt", 6),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnInt", 7),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2,
                    top7: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnBit", true),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnBit", true),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryField("ColumnBit", true),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryField("ColumnBit", true),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryField("ColumnBit", true),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryField("ColumnBit", true),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryField("ColumnBit", true),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        #endregion

        #region T7 - QueryFields

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnBit", true) },
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6,
                    top7: 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count(), result.Item7.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1,
                    top7: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnBit", true) },
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"),
                    fields7: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item7.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) },
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)",
                    hints7: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new[] { new QueryField("ColumnInt", 1) },
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new[] { new QueryField("ColumnInt", 2) },
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new[] { new QueryField("ColumnInt", 3) },
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new[] { new QueryField("ColumnInt", 4) },
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new[] { new QueryField("ColumnInt", 5) },
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new[] { new QueryField("ColumnInt", 6) },
                        tableName7: QueryMultipleTableNameSupport.TableName,
                        where7: new[] { new QueryField("ColumnInt", 7) },
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) },
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) },
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) },
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6",
                    cacheKey7: "CacheKey7");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnInt", 3) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnInt", 4) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnInt", 5) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnInt", 6) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnInt", 7) },
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2,
                    top7: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryFieldsWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnBit", true) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnBit", true) },
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new[] { new QueryField("ColumnBit", true) },
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new[] { new QueryField("ColumnBit", true) },
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new[] { new QueryField("ColumnBit", true) },
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new[] { new QueryField("ColumnBit", true) },
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new[] { new QueryField("ColumnBit", true) },
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        #endregion

        #region T7 - QueryGroup

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnBit", true)),
                    top1: 1,
                    top2: 2,
                    top3: 3,
                    top4: 4,
                    top5: 5,
                    top6: 6,
                    top7: 7);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { result.Item1.Count(), result.Item2.Count(), result.Item3.Count(), result.Item4.Count(), result.Item5.Count(), result.Item6.Count(), result.Item7.Count() });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 1,
                    top2: 1,
                    top3: 1,
                    top4: 1,
                    top5: 1,
                    top6: 1,
                    top7: 1);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 7, 1, 7, 1, 7, 1 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnBit", true)),
                    fields1: Field.From("Id", "ColumnInt"),
                    fields3: Field.From("Id", "ColumnInt"),
                    fields5: Field.From("Id", "ColumnInt"),
                    fields7: Field.From("Id", "ColumnInt"));

                // Assert
                CollectionAssert.AreEqual(new[] { false, true, false, true, false, true, false }, new[] { QueryMultipleTableNameSupport.HasNVarChar(result.Item1.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item2.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item3.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item4.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item5.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item6.First()), QueryMultipleTableNameSupport.HasNVarChar(result.Item7.First()) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                    hints1: "WITH (NOLOCK)",
                    hints2: "WITH (NOLOCK)",
                    hints3: "WITH (NOLOCK)",
                    hints4: "WITH (NOLOCK)",
                    hints5: "WITH (NOLOCK)",
                    hints6: "WITH (NOLOCK)",
                    hints7: "WITH (NOLOCK)");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupTransaction()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    connection.InsertAll(tables, transaction: transaction);

                    // Act
                    var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                        tableName1: QueryMultipleTableNameSupport.TableName,
                        where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                        tableName2: QueryMultipleTableNameSupport.TableName,
                        where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                        tableName3: QueryMultipleTableNameSupport.TableName,
                        where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                        tableName4: QueryMultipleTableNameSupport.TableName,
                        where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                        tableName5: QueryMultipleTableNameSupport.TableName,
                        where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                        tableName6: QueryMultipleTableNameSupport.TableName,
                        where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                        tableName7: QueryMultipleTableNameSupport.TableName,
                        where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                        transaction: transaction);

                    // Assert
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
                }
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                    traceKey: "CustomTraceKey",
                    trace: trace);

                // Assert
                CollectionAssert.AreEqual(new[] { "CustomTraceKey" }, trace.Keys.ToArray());
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                    statementBuilder: StatementBuilderMapper.Get<SqlConnection>());

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                    cache: new MemoryCache(),
                    cacheItemExpiration: 1,
                    cacheKey1: "CacheKey1",
                    cacheKey2: "CacheKey2",
                    cacheKey3: "CacheKey3",
                    cacheKey4: "CacheKey4",
                    cacheKey5: "CacheKey5",
                    cacheKey6: "CacheKey6",
                    cacheKey7: "CacheKey7");

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnInt", 3)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnInt", 4)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnInt", 5)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnInt", 6)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnInt", 7)),
                    commandTimeout: 30);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2), QueryMultipleTableNameSupport.First(result.Item3), QueryMultipleTableNameSupport.First(result.Item4), QueryMultipleTableNameSupport.First(result.Item5), QueryMultipleTableNameSupport.First(result.Item6), QueryMultipleTableNameSupport.First(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupWhereTopOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    top1: 2,
                    top2: 2,
                    top3: 2,
                    top4: 2,
                    top5: 2,
                    top6: 2,
                    top7: 2);

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4", "6,4", "2,4", "6,4", "2,4", "6,4", "2,4" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        [TestMethod]
        public async Task TestSqlConnectionQueryMultipleAsyncT7QueryGroupWhereOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            foreach (var table in tables)
            {
                table.ColumnBit = table.ColumnInt % 2 == 0;
            }

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = await connection.QueryMultipleAsync<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName3: QueryMultipleTableNameSupport.TableName,
                    where3: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName4: QueryMultipleTableNameSupport.TableName,
                    where4: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName5: QueryMultipleTableNameSupport.TableName,
                    where5: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName6: QueryMultipleTableNameSupport.TableName,
                    where6: new QueryGroup(new QueryField("ColumnBit", true)),
                    tableName7: QueryMultipleTableNameSupport.TableName,
                    where7: new QueryGroup(new QueryField("ColumnBit", true)),
                    orderBy1: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy2: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy3: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy4: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy5: new[] { new OrderField("ColumnInt", Order.Ascending) },
                    orderBy6: new[] { new OrderField("ColumnInt", Order.Descending) },
                    orderBy7: new[] { new OrderField("ColumnInt", Order.Ascending) });

                // Assert
                CollectionAssert.AreEqual(new[] { "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6", "6,4,2", "2,4,6" }, new[] { QueryMultipleTableNameSupport.Ints(result.Item1), QueryMultipleTableNameSupport.Ints(result.Item2), QueryMultipleTableNameSupport.Ints(result.Item3), QueryMultipleTableNameSupport.Ints(result.Item4), QueryMultipleTableNameSupport.Ints(result.Item5), QueryMultipleTableNameSupport.Ints(result.Item6), QueryMultipleTableNameSupport.Ints(result.Item7) });
            }
        }

        #endregion
    }
}
