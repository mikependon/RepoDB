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
    public class QueryMultipleTableNameTest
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
        public void TestSqlConnectionQueryMultipleT2WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    what1: new { ColumnInt = 1 },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    what2: new { ColumnInt = 2 });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public void TestSqlConnectionQueryMultipleT2WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: item => item.ColumnInt == 1,
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: item => item.ColumnInt == 2);

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public void TestSqlConnectionQueryMultipleT2ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryField("ColumnInt", 1),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryField("ColumnInt", 2));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public void TestSqlConnectionQueryMultipleT2QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new[] { new QueryField("ColumnInt", 1) },
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new[] { new QueryField("ColumnInt", 2) });

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public void TestSqlConnectionQueryMultipleT2QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
                    tableName1: QueryMultipleTableNameSupport.TableName,
                    where1: new QueryGroup(new QueryField("ColumnInt", 1)),
                    tableName2: QueryMultipleTableNameSupport.TableName,
                    where2: new QueryGroup(new QueryField("ColumnInt", 2)));

                // Assert
                CollectionAssert.AreEqual(new[] { 1, 2 }, new[] { QueryMultipleTableNameSupport.First(result.Item1), QueryMultipleTableNameSupport.First(result.Item2) });
            }
        }

        [TestMethod]
        public void TestSqlConnectionQueryMultipleT2QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT2QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT3QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT4QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT5QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT6QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7WhatWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7ExpressionWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryFieldsWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupRows()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupTop()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupOrderBy()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupFields()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupHints()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupTransaction()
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
                    var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupTraceKey()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);
            var trace = new QueryMultipleTableNameTrace();

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupStatementBuilder()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupCache()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupCommandTimeout()
        {
            // Setup
            var tables = Helper.CreateIdentityTables(7);

            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.InsertAll(tables);

                // Act
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupWhereTopOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
        public void TestSqlConnectionQueryMultipleT7QueryGroupWhereOrderBy()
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
                var result = connection.QueryMultiple<QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow, QueryMultipleTableNameRow>(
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
