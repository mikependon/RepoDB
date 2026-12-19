#region Copyright Attributions

// Copyright (c) 2020 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Enumerations;
using RepoDb.Exceptions;
using System;

namespace RepoDb.SqlServer.Tests.UnitTests
{
    [TestClass]
    public class StatementBuilderTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseSqlServer();
        }

        /// <summary>
        /// Wraps every MERGE statement whose identity column ('Field1') is a qualifier with the branch that inserts its value.
        /// </summary>
        private static string WithExplicitIdentity(string expected) =>
            System.Text.RegularExpressions.Regex.Replace(expected, @"MERGE \[Table\].*?;", match =>
            {
                var merge = match.Value;
                var source = System.Text.RegularExpressions.Regex.Match(merge, @"USING \( (.*?) \) AS S ON").Groups[1].Value;
                var join = System.Text.RegularExpressions.Regex.Match(merge, @"AS S ON \( (.*?) \) WHEN NOT MATCHED").Groups[1].Value;
                var parameter = System.Text.RegularExpressions.Regex.Match(source, @"(@\w+) AS \[Field1\]").Groups[1].Value;
                var insert = merge.Replace("INSERT ( ", "INSERT ( [Field1], ").Replace("VALUES ( ", "VALUES ( S.[Field1], ");

                return $"IF NULLIF({parameter}, 0) IS NOT NULL AND NOT EXISTS ( SELECT 1 FROM ( {source} ) AS S INNER JOIN [Table] AS T ON {join} ) " +
                    $"BEGIN SET IDENTITY_INSERT [Table] ON ; BEGIN TRY {insert} " +
                    "END TRY BEGIN CATCH SET IDENTITY_INSERT [Table] OFF ; THROW ; END CATCH ; SET IDENTITY_INSERT [Table] OFF ; END " +
                    $"ELSE {merge}";
            });

        #region CreateBatchQuery

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryFirstBatch()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 0,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [Table] " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 0 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQuerySecondBatch()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 1,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [Table] " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 10 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 0,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: null,
                hints: SqlServerTableHints.NoLock);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [dbo].[Table] WITH (NOLOCK) " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 0 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";
            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 0,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [dbo].[Table] " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 0 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";
            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 0,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [dbo].[Table] " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 0 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";
            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryWithWhereExpression()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var where = new QueryGroup(new QueryField("Field1", Operation.NotEqual, 1));
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 1,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: where);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [Table] " +
                $"WHERE ([Field1] <> @Field1) " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 10 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";
            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateBatchQueryWithWhereExpressionUniqueField()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var where = new QueryGroup(new QueryField("Id", Operation.NotEqual, 1));
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateBatchQuery(tableName: tableName,
                fields: fields,
                page: 1,
                rowsPerBatch: 10,
                orderBy: orderBy,
                where: where);
            var expected = $"" +
                $"SELECT [Field1], [Field2] " +
                $"FROM [Table] " +
                $"WHERE ([Id] <> @Id) " +
                $"ORDER BY [Field1] ASC " +
                $"OFFSET 10 " +
                $"ROWS FETCH NEXT 10 ROWS ONLY ;";
            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfTheTableIsNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = (string)null;
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: 0,
                    rowsPerBatch: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfTheTableIsEmpty()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: 0,
                    rowsPerBatch: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfTheTableIsWhitespace()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = " ";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: 0,
                    rowsPerBatch: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfTheFieldsAreNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<MissingFieldsException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: null,
                    page: 0,
                    rowsPerBatch: 10,
                    orderBy: orderBy,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfThereAreNoOrderFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<EmptyException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: 0,
                    rowsPerBatch: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfThePageIsLessThanZero()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: -1,
                    rowsPerBatch: 10,
                    orderBy: orderBy,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateBatchQueryIfTheRowsPerBatchIsLessThanOne()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                statementBuilder.CreateBatchQuery(tableName: tableName,
                    fields: fields,
                    page: 0,
                    rowsPerBatch: 0,
                    orderBy: orderBy,
                    where: null));
        }
        #endregion

        #region CreateCountAll

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountAll()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";

            // Act
            var actual = statementBuilder.CreateCountAll(tableName: tableName, hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountAllWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var hints = "WITH (NOLOCK)";

            // Act
            var actual = statementBuilder.CreateCountAll(tableName: tableName,
                hints: hints);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [Table] WITH (NOLOCK) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountAllWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";

            // Act
            var actual = statementBuilder.CreateCountAll(tableName: tableName,
                hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [dbo].[Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountAllWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";

            // Act
            var actual = statementBuilder.CreateCountAll(tableName: tableName,
                hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [dbo].[Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        #endregion

        #region CreateCount

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCount()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountWithWhereExpression()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var where = new QueryGroup(new QueryField("Id", 1));

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                where: where);
            var expected = $"" +
                $"SELECT COUNT_BIG (*) AS [CountValue] " +
                $"FROM [Table] " +
                $"WHERE ([Id] = @Id) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var hints = "WITH (NOLOCK)";

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                hints: hints);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [Table] WITH (NOLOCK) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountWithWhereExpressionAndWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var where = new QueryGroup(new QueryField("Id", 1));
            var hints = "WITH (NOLOCK)";

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                where: where,
                hints: hints);
            var expected = $"" +
                $"SELECT COUNT_BIG (*) AS [CountValue] " +
                $"FROM [Table] WITH (NOLOCK) " +
                $"WHERE ([Id] = @Id) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [dbo].[Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateCountWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";

            // Act
            var actual = statementBuilder.CreateCount(tableName: tableName,
                hints: null);
            var expected = "SELECT COUNT_BIG (*) AS [CountValue] FROM [dbo].[Table] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        #endregion

        #region CreateInsertAll

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( VALUES " +
                $"( @Field2, @Field3 , @__RepoDb_OrderColumn_0 ) ) AS S " +
                $"( [Field2], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"OUTPUT CONVERT(INT, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithIdentityAsBigInt()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(long), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] BIGINT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( VALUES " +
                $"( @Field2, @Field3 , @__RepoDb_OrderColumn_0 ) ) AS S " +
                $"( [Field2], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"OUTPUT CONVERT(BIGINT, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithPrimaryAndIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( VALUES " +
                $"( @Field1, @Field3 , @__RepoDb_OrderColumn_0 ) ) AS S " +
                $"( [Field1], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field3] ) " +
                $"OUTPUT CONVERT(INT, [INSERTED].[Field2]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithPrimaryAndIdentityAsBigInt()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(long), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] BIGINT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( VALUES " +
                $"( @Field1, @Field3 , @__RepoDb_OrderColumn_0 ) ) AS S " +
                $"( [Field1], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field3] ) " +
                $"OUTPUT CONVERT(BIGINT, [INSERTED].[Field2]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithIdentityForThreeBatches()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 3,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( VALUES " +
                $"( @Field2, @Field3 , @__RepoDb_OrderColumn_0 ) , " +
                $"( @Field2_1, @Field3_1 , @__RepoDb_OrderColumn_1 ) , " +
                $"( @Field2_2, @Field3_2 , @__RepoDb_OrderColumn_2 ) ) AS S " +
                $"( [Field2], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"OUTPUT CONVERT(INT, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithIdentityWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 1,
                primaryField: null,
                identityField: identityField,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( VALUES " +
                $"( @Field2, @Field3 , @__RepoDb_OrderColumn_0 ) ) AS S " +
                $"( [Field2], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"OUTPUT CONVERT(INT, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertAllWithIdentityForThreeBatchesWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: tableName,
                fields: fields,
                batchSize: 3,
                primaryField: null,
                identityField: identityField,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( VALUES " +
                $"( @Field2, @Field3 , @__RepoDb_OrderColumn_0 ) , " +
                $"( @Field2_1, @Field3_1 , @__RepoDb_OrderColumn_1 ) , " +
                $"( @Field2_2, @Field3_2 , @__RepoDb_OrderColumn_2 ) ) AS S " +
                $"( [Field2], [Field3] , [__RepoDb_OrderColumn] ) " +
                $"ON 1 = 0 " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"OUTPUT CONVERT(INT, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        #endregion

        #region CreateInsert

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsert()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field1], [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field2, @Field3 ) ; " +
                $"SELECT NULL AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"INSERT INTO [dbo].[Table] " +
                $"( [Field1], [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field2, @Field3 ) ; " +
                $"SELECT NULL AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"INSERT INTO [dbo].[Table] " +
                $"( [Field1], [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field2, @Field3 ) ; " +
                $"SELECT NULL AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field1], [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field2, @Field3 ) ; " +
                $"SELECT CONVERT(INT, @Field1) AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field2, @Field3 ) ; " +
                $"SELECT CONVERT(INT, SCOPE_IDENTITY()) AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithIdentityAsBigInt()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(long), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field2, @Field3 ) ; " +
                $"SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithPrimaryAndIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field1], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field3 ) ; " +
                $"SELECT CONVERT(INT, SCOPE_IDENTITY()) AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithPrimaryAndIdentityAsBigInt()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(long), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"INSERT INTO [Table] " +
                $"( [Field1], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field3 ) ; " +
                $"SELECT CONVERT(BIGINT, SCOPE_IDENTITY()) AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            var actual = statementBuilder.CreateInsert(tableName: tableName,
                fields: fields,
                primaryField: null,
                identityField: null,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"INSERT INTO [Table] WITH (TABLOCK) " +
                $"( [Field1], [Field2], [Field3] ) " +
                $"VALUES " +
                $"( @Field1, @Field2, @Field3 ) ; " +
                $"SELECT NULL AS [Result] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        #endregion

        #region CreateMergeAll

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAll()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [dbo].[Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [dbo].[Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithCoveredPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithCoveredPrimaryAsIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identifyField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: primaryField,
                identityField: primaryField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithUncoveredPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Id", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Id], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithCoveredIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithUncoveredIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Id", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Id], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithCoveredPrimaryButWithoutQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: null,
                batchSize: 1,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithCoveredPrimaryAndWithCoveredIdentityButWithoutQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: null,
                batchSize: 1,
                primaryField: primaryField,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field2], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithIdentityForThreeBatches()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 3,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1_1 AS [Field1], @Field2_1 AS [Field2], @Field3_1 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_1 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1_2 AS [Field1], @Field2_2 AS [Field2], @Field3_2 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_2 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 1,
                primaryField: null,
                identityField: null,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeAllWithIdentityForThreeBatchesWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                batchSize: 3,
                primaryField: null,
                identityField: identityField,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT, [__RepoDb_OrderColumn] INT ) ; " +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_0 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( SELECT @Field1_1 AS [Field1], @Field2_1 AS [Field2], @Field3_1 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_1 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( SELECT @Field1_2 AS [Field1], @Field2_2 AS [Field2], @Field3_2 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1], @__RepoDb_OrderColumn_2 INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ; " +
                $"SELECT [Result], [__RepoDb_OrderColumn] FROM @__RepoDb_OutputTable ORDER BY [__RepoDb_OrderColumn] ;";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfThereAreNoFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var qualifiers = Field.From("Id");

            // Act
            Assert.Throws<MissingFieldsException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: null,
                    qualifiers: qualifiers,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfThereAreNoPrimaryAndNoQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            Assert.Throws<MissingQualifierFieldsException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfTheQualifiersAreNotPresentAtTheGivenFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Id");

            // Act
            Assert.Throws<InvalidQualifiersException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfThePrimaryAsQualifierIsNotPresentAtTheGivenFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Id", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidQualifiersException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    batchSize: 1,
                    primaryField: primaryField,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfTheTableIsNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = (string)null;
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfTheTableIsEmpty()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfTheTableIsWhitespace()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = " ";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    batchSize: 1,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfThePrimaryIsNotReallyAPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: false, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidOperationException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    batchSize: 1,
                    primaryField: primaryField,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeAllIfTheIdentityIsNotReallyAnIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identifyField = new DbField("Field2", isPrimary: false, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidOperationException>(() =>
                statementBuilder.CreateMergeAll(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    batchSize: 1,
                    primaryField: null,
                    identityField: identifyField));
        }

        #endregion

        #region CreateMerge

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMerge()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [dbo].[Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: null);
            var expected = $"" +
                $"MERGE [dbo].[Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithCoveredPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithCoveredPrimaryAsIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identifyField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: primaryField,
                identityField: primaryField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithUncoveredPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var primaryField = new DbField("Id", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Id] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithCoveredIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Field1", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field2], [Field3] ) " +
                $"VALUES ( S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";
            expected = WithExplicitIdentity(expected);

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithUncoveredIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identityField = new DbField("Id", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Id] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithCoveredPrimaryButWithoutQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: null,
                primaryField: primaryField,
                identityField: null);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field1] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithCoveredPrimaryAndWithCoveredIdentityButWithoutQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);
            var identityField = new DbField("Field2", isPrimary: false, isIdentity: true, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: null,
                primaryField: primaryField,
                identityField: identityField);
            var expected = $"" +
                $"MERGE [Table] AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field3] = S.[Field3] " +
                $"OUTPUT INSERTED.[Field2] INTO @__RepoDb_OutputTable ( [Result] ) ; " +
                $"SELECT [Result] FROM @__RepoDb_OutputTable ;";
            expected = $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] INT ) ; {expected}";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            var actual = statementBuilder.CreateMerge(tableName: tableName,
                fields: fields,
                qualifiers: qualifiers,
                primaryField: null,
                identityField: null,
                hints: SqlServerTableHints.TabLock);
            var expected = $"" +
                $"MERGE [Table] WITH (TABLOCK) AS T " +
                $"USING ( SELECT @Field1 AS [Field1], @Field2 AS [Field2], @Field3 AS [Field3] ) " +
                $"AS S ON ( (S.[Field1] = T.[Field1] OR (S.[Field1] IS NULL AND T.[Field1] IS NULL)) ) " +
                $"WHEN NOT MATCHED THEN " +
                $"INSERT ( [Field1], [Field2], [Field3] ) " +
                $"VALUES ( S.[Field1], S.[Field2], S.[Field3] ) " +
                $"WHEN MATCHED THEN " +
                $"UPDATE SET T.[Field1] = S.[Field1], T.[Field2] = S.[Field2], T.[Field3] = S.[Field3] ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfThereAreNoFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var qualifiers = Field.From("Id");

            // Act
            Assert.Throws<MissingFieldsException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: null,
                    qualifiers: qualifiers,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfThereAreNoPrimaryAndNoQualifiers()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });

            // Act
            Assert.Throws<MissingQualifierFieldsException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfTheQualifiersAreNotPresentAtTheGivenFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Id");

            // Act
            Assert.Throws<InvalidQualifiersException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfThePrimaryAsQualifierIsNotPresentAtTheGivenFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Id", isPrimary: true, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidQualifiersException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    primaryField: primaryField,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfTheTableIsNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = (string)null;
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfTheTableIsEmpty()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfTheTableIsWhitespace()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = " ";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: qualifiers,
                    primaryField: null,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfThePrimaryIsNotReallyAPrimary()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var primaryField = new DbField("Field1", isPrimary: false, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidOperationException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    primaryField: primaryField,
                    identityField: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateMergeIfTheIdentityIsNotReallyAnIdentity()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2", "Field3" });
            var qualifiers = Field.From("Field1");
            var identifyField = new DbField("Field2", isPrimary: false, isIdentity: false, isNullable: false, typeof(int), size: null, precision: null, scale: null, databaseType: null);

            // Act
            Assert.Throws<InvalidOperationException>(() =>
                statementBuilder.CreateMerge(tableName: tableName,
                    fields: fields,
                    qualifiers: null,
                    primaryField: null,
                    identityField: identifyField));
        }

        #endregion

        #region CreateSkipQuery

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryFirstBatch()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 0,
                take: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (10) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [Table] " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 1 AND 10) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQuerySecondBatch()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 10,
                take: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (20) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [Table] " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 11 AND 20) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryWithHints()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 0,
                take: 10,
                orderBy: orderBy,
                where: null,
                hints: SqlServerTableHints.NoLock);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (10) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [dbo].[Table] WITH (NOLOCK) " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 1 AND 10) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryWithQuotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "[dbo].[Table]";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 0,
                take: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (10) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [dbo].[Table] " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 1 AND 10) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryWithUnquotedTableSchema()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "dbo.Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 0,
                take: 10,
                orderBy: orderBy,
                where: null);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (10) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [dbo].[Table] " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 1 AND 10) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryWithWhereExpression()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var where = new QueryGroup(new QueryField("Field1", Operation.NotEqual, 1));
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 10,
                take: 10,
                orderBy: orderBy,
                where: where);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (20) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [Table] " +
                $"WHERE ([Field1] <> @Field1) " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 11 AND 20) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateSkipQueryWithWhereExpressionUniqueField()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var where = new QueryGroup(new QueryField("Id", Operation.NotEqual, 1));
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            var actual = statementBuilder.CreateSkipQuery(tableName: tableName,
                fields: fields,
                skip: 10,
                take: 10,
                orderBy: orderBy,
                where: where);
            var expected = $"" +
                $"WITH CTE AS " +
                $"( " +
                $"SELECT TOP (20) ROW_NUMBER() OVER ( ORDER BY [Field1] ASC ) AS [RowNumber], [Field1], [Field2] " +
                $"FROM [Table] " +
                $"WHERE ([Id] <> @Id) " +
                $"ORDER BY [Field1] ASC " +
                $") " +
                $"SELECT [Field1], [Field2] " +
                $"FROM CTE " +
                $"WHERE ([RowNumber] BETWEEN 11 AND 20) ;";

            // Assert
            Assert.AreEqual(expected, actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfTheTableIsNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = (string)null;
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: 0,
                    take: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfTheTableIsEmpty()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: 0,
                    take: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfTheTableIsWhitespace()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = " ";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<ArgumentNullException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: 0,
                    take: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfTheFieldsAreNull()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<MissingFieldsException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: null,
                    skip: 0,
                    take: 10,
                    orderBy: orderBy,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfThereAreNoOrderFields()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });

            // Act
            Assert.Throws<EmptyException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: 0,
                    take: 10,
                    orderBy: null,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfThePageIsLessThanZero()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: -1,
                    take: 10,
                    orderBy: orderBy,
                    where: null));
        }

        [TestMethod]
        public void ThrowExceptionOnSqlServerStatementBuilderCreateSkipQueryIfTheRowsPerBatchIsLessThanOne()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var tableName = "Table";
            var fields = Field.From(new[] { "Field1", "Field2" });
            var orderBy = OrderField.Parse(new { Field1 = Order.Ascending });

            // Act
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                statementBuilder.CreateSkipQuery(tableName: tableName,
                    fields: fields,
                    skip: 0,
                    take: 0,
                    orderBy: orderBy,
                    where: null));
        }
        #endregion

        #region KeyDatabaseType

        [TestMethod]
        [DataRow(typeof(string), 1000, "NVARCHAR(1000)")]
        [DataRow(typeof(string), null, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), -1, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), 4001, "NVARCHAR(MAX)")]
        [DataRow(typeof(byte[]), 16, "VARBINARY(16)")]
        [DataRow(typeof(byte[]), null, "VARBINARY(MAX)")]
        [DataRow(typeof(int), 4, "INT")]
        public void TestSqlServerStatementBuilderCreateInsertWithPrimaryKeyTypeFromSize(Type type, int? size, string expectedType)
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var fields = Field.From(new[] { "Field1", "Field2" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, type, size, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsert(tableName: "Table",
                fields: fields,
                primaryField: primaryField,
                identityField: null);

            // Assert
            Assert.AreEqual($"INSERT INTO [Table] ( [Field1], [Field2] ) VALUES ( @Field1, @Field2 ) ; SELECT CONVERT({expectedType}, @Field1) AS [Result] ;", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        [DataRow(typeof(string), 1000, "NVARCHAR(1000)")]
        [DataRow(typeof(string), null, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), -1, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), 4001, "NVARCHAR(MAX)")]
        [DataRow(typeof(byte[]), 16, "VARBINARY(16)")]
        [DataRow(typeof(byte[]), null, "VARBINARY(MAX)")]
        [DataRow(typeof(int), 4, "INT")]
        public void TestSqlServerStatementBuilderCreateInsertAllWithPrimaryKeyTypeFromSize(Type type, int? size, string expectedType)
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var fields = Field.From(new[] { "Field1", "Field2" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, type, size, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateInsertAll(tableName: "Table",
                fields: fields,
                batchSize: 1,
                primaryField: primaryField,
                identityField: null);

            // Assert
            StringAssert.StartsWith(actual, $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] {expectedType}, [__RepoDb_OrderColumn] INT ) ; ", StringComparison.Ordinal);
            StringAssert.Contains(actual, $"OUTPUT CONVERT({expectedType}, [INSERTED].[Field1]), S.[__RepoDb_OrderColumn] INTO @__RepoDb_OutputTable ( [Result], [__RepoDb_OrderColumn] ) ", StringComparison.Ordinal);
        }

        [TestMethod]
        [DataRow(typeof(string), 1000, "NVARCHAR(1000)")]
        [DataRow(typeof(string), null, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), -1, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), 4001, "NVARCHAR(MAX)")]
        [DataRow(typeof(byte[]), 16, "VARBINARY(16)")]
        [DataRow(typeof(byte[]), null, "VARBINARY(MAX)")]
        [DataRow(typeof(int), 4, "INT")]
        public void TestSqlServerStatementBuilderCreateMergeWithPrimaryKeyTypeFromSize(Type type, int? size, string expectedType)
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var fields = Field.From(new[] { "Field1", "Field2" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, type, size, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMerge(tableName: "Table",
                fields: fields,
                qualifiers: Field.From("Field1"),
                primaryField: primaryField,
                identityField: null);

            // Assert
            StringAssert.StartsWith(actual, $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] {expectedType} ) ; ", StringComparison.Ordinal);
            StringAssert.Contains(actual, "OUTPUT INSERTED.[Field1] INTO @__RepoDb_OutputTable ( [Result] )", StringComparison.Ordinal);
        }

        [TestMethod]
        [DataRow(typeof(string), 1000, "NVARCHAR(1000)")]
        [DataRow(typeof(string), null, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), -1, "NVARCHAR(MAX)")]
        [DataRow(typeof(string), 4001, "NVARCHAR(MAX)")]
        [DataRow(typeof(byte[]), 16, "VARBINARY(16)")]
        [DataRow(typeof(byte[]), null, "VARBINARY(MAX)")]
        [DataRow(typeof(int), 4, "INT")]
        public void TestSqlServerStatementBuilderCreateMergeAllWithPrimaryKeyTypeFromSize(Type type, int? size, string expectedType)
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var fields = Field.From(new[] { "Field1", "Field2" });
            var primaryField = new DbField("Field1", isPrimary: true, isIdentity: false, isNullable: false, type, size, precision: null, scale: null, databaseType: null);

            // Act
            var actual = statementBuilder.CreateMergeAll(tableName: "Table",
                fields: fields,
                qualifiers: Field.From("Field1"),
                batchSize: 1,
                primaryField: primaryField,
                identityField: null);

            // Assert
            StringAssert.StartsWith(actual, $"DECLARE @__RepoDb_OutputTable TABLE ( [Result] {expectedType}, [__RepoDb_OrderColumn] INT ) ; ", StringComparison.Ordinal);
        }

        #endregion
    }
}
