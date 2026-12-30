#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Interfaces;
using RepoDb.Requests;
using RepoDb.UnitTests.CustomObjects;
using System;
using System.Collections.Generic;

namespace RepoDb.UnitTests.Cachers
{
    /// <summary>
    /// Covers issue #1412: the SQL text cache must not return the text of another provider, or of another request with the same hashcode.
    /// </summary>
    [TestClass]
    public class CommandTextCacheRequestEqualityTest
    {
        [TestInitialize]
        public void Initialize()
        {
            StatementBuilderMapper.Add<BracketDbConnection>(new BracketStatementBuilder(), true);
            StatementBuilderMapper.Add<QuoteDbConnection>(new QuoteStatementBuilder(), true);
            CommandTextCache.Flush();
        }

        [TestCleanup]
        public void Cleanup()
        {
            CommandTextCache.Flush();
        }

        #region SubClasses

        private class BracketDbConnection : CustomDbConnection { }

        private class QuoteDbConnection : CustomDbConnection { }

        private class BracketStatementBuilder : CustomStatementBuilder, IStatementBuilder
        {
            public new string CreateCountAll(string tableName,
                string hints = null) =>
                string.Concat("SELECT COUNT (*) FROM [", tableName, "];");
        }

        private class QuoteStatementBuilder : CustomStatementBuilder, IStatementBuilder
        {
            public new string CreateCountAll(string tableName,
                string hints = null) =>
                string.Concat("SELECT COUNT (*) FROM \"", tableName, "\";");
        }

        #endregion

        #region Methods

        [TestMethod]
        public void TestCommandTextCacheWithTheSameTableOnTwoConnectionTypes()
        {
            // Act
            var bracket = CommandTextCache.GetCountAllText(new CountAllRequest("Person", new BracketDbConnection(), null));
            var quote = CommandTextCache.GetCountAllText(new CountAllRequest("Person", new QuoteDbConnection(), null));

            // Assert
            Assert.AreEqual("SELECT COUNT (*) FROM [Person];", bracket, StringComparer.Ordinal);
            Assert.AreEqual("SELECT COUNT (*) FROM \"Person\";", quote, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestCommandTextCacheWithTheSameTableAndTwoStatementBuilders()
        {
            // Setup
            var connection = new BracketDbConnection();

            // Act
            var bracket = CommandTextCache.GetCountAllText(new CountAllRequest("Person", connection, null, statementBuilder: new BracketStatementBuilder()));
            var quote = CommandTextCache.GetCountAllText(new CountAllRequest("Person", connection, null, statementBuilder: new QuoteStatementBuilder()));

            // Assert
            Assert.AreEqual("SELECT COUNT (*) FROM [Person];", bracket, StringComparer.Ordinal);
            Assert.AreEqual("SELECT COUNT (*) FROM \"Person\";", quote, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestCommandTextCacheWithTwoTablesWithTheSameRequestHashCode()
        {
            // Setup
            var (nameA, nameB) = FindTableNamesWithTheSameRequestHashCode();
            var connection = new BracketDbConnection();

            // Act
            var textA = CommandTextCache.GetCountAllText(new CountAllRequest(nameA, connection, null));
            var textB = CommandTextCache.GetCountAllText(new CountAllRequest(nameB, connection, null));

            // Assert
            Assert.AreEqual(string.Concat("SELECT COUNT (*) FROM [", nameA, "];"), textA, StringComparer.Ordinal);
            Assert.AreEqual(string.Concat("SELECT COUNT (*) FROM [", nameB, "];"), textB, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestRequestEquality()
        {
            // Setup
            var connection = new BracketDbConnection();
            var fields = Field.From("Id", "Name");

            // Assert
            Assert.AreEqual(new CountAllRequest("Person", connection, null), new CountAllRequest("Person", new BracketDbConnection(), null));
            Assert.AreEqual(new QueryAllRequest("Person", connection, null, fields), new QueryAllRequest("Person", connection, null, Field.From("Id", "Name")));
            Assert.AreNotEqual(new CountAllRequest("Person", connection, null), new CountAllRequest("Person", new QuoteDbConnection(), null));
            Assert.AreNotEqual(new CountAllRequest("Person", connection, null), new CountAllRequest("Person", connection, null, "WITH (NOLOCK)"));
            Assert.AreNotEqual(new QueryAllRequest("Person", connection, null, fields), new QueryAllRequest("Person", connection, null, Field.From("Name", "Id")));
            Assert.AreNotEqual<BaseRequest>(new CountAllRequest("Person", connection, null), new DeleteAllRequest("Person", connection, null));
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Generates table names until two of them give the same hashcode for a 'CountAll' request: with a 32-bit hashcode
        /// this takes about 80,000 names.
        /// </summary>
        private static (string, string) FindTableNamesWithTheSameRequestHashCode()
        {
            var connection = new BracketDbConnection();
            var names = new Dictionary<int, string>();
            for (var index = 0; index < 10_000_000; index++)
            {
                var name = string.Concat("Table", index.ToString());
                var hashCode = new CountAllRequest(name, connection, null).GetHashCode();
                if (names.TryGetValue(hashCode, out var existing))
                {
                    return (existing, name);
                }
                names.Add(hashCode, name);
            }
            throw new InvalidOperationException("No two table names with the same hashcode were found.");
        }

        #endregion
    }
}
