#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Oracle.ManagedDataAccess.Client;

namespace RepoDb.Oracle.UnitTests.StatementBuilders
{
    /// <summary>
    /// Verifies the merge statements of a table whose identity column is, or is not, a qualifier.
    /// </summary>
    [TestClass]
    public class OracleStatementBuilderIdentityQualifierTest
    {
        private static readonly DbField Identity = new DbField("Id", true, true, false, typeof(long), null, null, null, "NUMBER");

        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseOracle();
        }

        private static string Create(bool all, string qualifier)
        {
            var statementBuilder = StatementBuilderMapper.Get<OracleConnection>();
            var fields = Field.From("Id", "Name", "Note");

            return all ?
                statementBuilder.CreateMergeAll("Table", fields, Field.From(qualifier), 1, Identity, Identity) :
                statementBuilder.CreateMerge("Table", fields, Field.From(qualifier), Identity, Identity);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TestOracleStatementBuilderMergeWithIdentityQualifierInsertsTheIdentity(bool all)
        {
            // Act
            var actual = Create(all, "Id");

            // Assert
            StringAssert.Contains(actual, "IF l_repodb_count = 0 THEN ");
            StringAssert.Contains(actual, "INSERT ( \"Id\", \"Name\", \"Note\" )");
            StringAssert.Contains(actual, "INSERT ( \"Name\", \"Note\" )");
            Assert.IsFalse(actual.Contains("T.\"Id\" = S.\"Id\""));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TestOracleStatementBuilderMergeWithOtherQualifierDoesNotInsertTheIdentity(bool all)
        {
            // Act
            var actual = Create(all, "Name");

            // Assert
            Assert.IsFalse(actual.Contains("l_repodb_count"));
            Assert.IsFalse(actual.Contains("INSERT ( \"Id\""));
        }
    }
}
