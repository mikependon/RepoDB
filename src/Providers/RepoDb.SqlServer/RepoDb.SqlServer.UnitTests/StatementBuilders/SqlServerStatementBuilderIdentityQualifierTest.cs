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
    /// Verifies the merge statements of a table whose identity column is, or is not, a qualifier.
    /// </summary>
    [TestClass]
    public class SqlServerStatementBuilderIdentityQualifierTest
    {
        private static readonly DbField Identity = new DbField("Id", true, true, false, typeof(int), null, null, null, "int");

        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseSqlServer();
        }

        private static string Create(bool all, string qualifier)
        {
            var statementBuilder = StatementBuilderMapper.Get<SqlConnection>();
            var fields = Field.From("Id", "Name", "Note");

            return all ?
                statementBuilder.CreateMergeAll("Table", fields, Field.From(qualifier), 2, Identity, Identity) :
                statementBuilder.CreateMerge("Table", fields, Field.From(qualifier), Identity, Identity);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TestSqlServerStatementBuilderMergeWithIdentityQualifierInsertsTheIdentity(bool all)
        {
            // Act
            var actual = Create(all, "Id");

            // Assert
            StringAssert.Contains(actual, "SET IDENTITY_INSERT [Table] ON ;");
            StringAssert.Contains(actual, "BEGIN CATCH SET IDENTITY_INSERT [Table] OFF ; THROW ; END CATCH ;");
            StringAssert.Contains(actual, "INSERT ( [Id], [Name], [Note] )");
            StringAssert.Contains(actual, "INSERT ( [Name], [Note] )");
            Assert.IsFalse(actual.Contains("T.[Id] = S.[Id]"));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TestSqlServerStatementBuilderMergeWithOtherQualifierDoesNotInsertTheIdentity(bool all)
        {
            // Act
            var actual = Create(all, "Name");

            // Assert
            Assert.IsFalse(actual.Contains("IDENTITY_INSERT"));
            Assert.IsFalse(actual.Contains("INSERT ( [Id]"));
        }
    }
}
