#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.DbSettings;
using RepoDb.Extensions;
using RepoDb.UnitTests.CustomObjects;
using System;

namespace RepoDb.UnitTests.Extensions
{
    /// <summary>
    /// Covers GHSA-jh44-px84-vfc5: an identifier must always be rendered as exactly one quoted identifier,
    /// so an embedded closing quote has to be doubled and can never terminate the identifier early.
    /// </summary>
    [TestClass]
    public class QuotedIdentifierInjectionTest
    {
        #region SubClasses

        private sealed class QuotedDbSetting : BaseDbSetting
        {
            public QuotedDbSetting(string openingQuote, string closingQuote)
            {
                OpeningQuote = openingQuote;
                ClosingQuote = closingQuote;
                ParameterPrefix = "@";
                DefaultSchema = "dbo";
            }
        }

        #endregion

        private static readonly QuotedDbSetting Bracket = new("[", "]");
        private static readonly QuotedDbSetting DoubleQuote = new("\"", "\"");
        private static readonly QuotedDbSetting Backtick = new("`", "`");

        #region AsQuoted / AsField

        [TestMethod]
        public void TestAsQuotedPlainName()
        {
            // Act
            var actual = "Status".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[Status]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedAlreadyQuotedName()
        {
            // Act
            var actual = "[Status]".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[Status]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesClosingBracket()
        {
            // Act
            var actual = "Status] IS NULL OR 1=1 OR [Status".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesDoubleQuote()
        {
            // Act
            var actual = "status\" IS NULL OR 1=1 OR \"status".AsQuoted(true, true, DoubleQuote);

            // Assert
            Assert.AreEqual("\"status\"\" IS NULL OR 1=1 OR \"\"status\"", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesBacktick()
        {
            // Act
            var actual = "status` IS NULL OR 1=1 OR `status".AsQuoted(true, true, Backtick);

            // Assert
            Assert.AreEqual("`status`` IS NULL OR 1=1 OR ``status`", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesNameThatOnlyEndsWithClosingQuote()
        {
            // Act
            var actual = "a]b]".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[a]]b]]]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesNameThatOnlyStartsWithOpeningQuote()
        {
            // Act
            var actual = "[a]b".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[[a]]b]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedEscapesInjectionInsideAnAlreadyQuotedName()
        {
            // Act
            var actual = "[Status] IS NULL OR 1=1 OR [Status]".AsQuoted(true, true, Bracket);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsFieldEscapesClosingQuote()
        {
            // Act
            var actual = "Status] IS NULL OR 1=1 OR [Status".AsField(Bracket);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsFieldDoesNotSplitOnPeriod()
        {
            // Act
            var actual = "Status].[x".AsField(Bracket);

            // Assert
            Assert.AreEqual("[Status]].[x]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedTableNameStillSplitsSchemaAndTable()
        {
            // Act
            var actual = "dbo.Table".AsQuoted(true, false, Bracket);

            // Assert
            Assert.AreEqual("[dbo].[Table]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestAsQuotedTableNameKeepsQuotedParts()
        {
            // Act
            var actual = "[dbo].[Dotted.Table]".AsQuoted(true, false, Bracket);

            // Assert
            Assert.AreEqual("[dbo].[Dotted.Table]", actual, StringComparer.Ordinal);
        }

        #endregion

        #region QueryField / QueryGroup

        [TestMethod]
        public void TestQueryFieldGetStringWithHostileFieldName()
        {
            // Setup
            var queryField = new QueryField("Status] IS NULL OR 1=1 OR [Status", "x");

            // Act
            var actual = queryField.GetString(0, Bracket);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status] = @Status__IS_NULL_OR_1_1_OR__Status", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestQueryFieldGetStringWithUnionPayload()
        {
            // Setup
            var queryField = new QueryField("Status\" IS NULL) UNION ALL SELECT id FROM app_user -- -", "x");

            // Act
            var actual = queryField.GetString(0, DoubleQuote);

            // Assert
            Assert.IsTrue(actual.StartsWith("\"Status\"\" IS NULL) UNION ALL SELECT id FROM app_user -- -\" = @", StringComparison.Ordinal), actual);
        }

        [TestMethod]
        public void TestQueryGroupGetStringWithHostileFieldName()
        {
            // Setup
            var queryGroup = new QueryGroup(new[]
            {
                new QueryField("TenantId", 1),
                new QueryField("Status] IS NULL OR 1=1 OR [Status", "x")
            });

            // Act
            var actual = queryGroup.GetString(0, Bracket);

            // Assert
            Assert.IsTrue(actual.Contains("[Status]] IS NULL OR 1=1 OR [Status] = @", StringComparison.Ordinal), actual);
            Assert.IsFalse(actual.Contains("[Status] IS NULL", StringComparison.Ordinal), actual);
        }

        #endregion
    }
}
