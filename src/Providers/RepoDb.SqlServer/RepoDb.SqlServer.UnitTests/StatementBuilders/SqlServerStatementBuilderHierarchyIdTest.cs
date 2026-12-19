#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RepoDb.SqlServer.Tests.UnitTests.StatementBuilders
{
    /// <summary>
    /// Verifies the statements of a table with a <c>hierarchyid</c> key.
    /// </summary>
    [TestClass]
    public class SqlServerStatementBuilderHierarchyIdTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseSqlServer();
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateInsertConvertsTheHierarchyIdKey()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var key = new DbField("Node", true, false, false, typeof(object), null, null, null, "hierarchyid");
            var fields = Field.From("Node", "Name");

            // Act
            var actual = statementBuilder.CreateInsert("Table", fields, key, null);

            // Assert
            StringAssert.Contains(actual, "CONVERT([hierarchyid], @Node)");
        }

        [TestMethod]
        public void TestSqlServerStatementBuilderCreateMergeHoldsTheHierarchyIdKey()
        {
            // Setup
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var key = new DbField("Node", true, false, false, typeof(object), null, null, null, "hierarchyid");
            var fields = Field.From("Node", "Name");

            // Act
            var actual = statementBuilder.CreateMerge("Table", fields, null, key, null);

            // Assert
            StringAssert.Contains(actual, "TABLE ( [Result] [hierarchyid] )");
        }
    }
}
