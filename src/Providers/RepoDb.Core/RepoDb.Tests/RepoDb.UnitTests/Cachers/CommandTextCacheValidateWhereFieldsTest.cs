#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Exceptions;
using RepoDb.Extensions.QueryFields;
using RepoDb.UnitTests.CustomObjects;
using System;

namespace RepoDb.UnitTests.Cachers
{
    /// <summary>
    /// Covers GHSA-jh44-px84-vfc5: the field names of a where clause must be validated against the table,
    /// the same way the order fields are, before they reach the SQL statement.
    /// </summary>
    [TestClass]
    public class CommandTextCacheValidateWhereFieldsTest
    {
        private static readonly CustomDbSetting DbSetting = new();

        private static DbFieldCollection CreateDbFields() =>
            new(
            [
                new DbField("Id", true, true, false, typeof(long), null, null, null, null),
                new DbField("TenantId", false, false, false, typeof(long), null, null, null, null),
                new DbField("Status", false, false, false, typeof(string), 32, null, null, null)
            ],
            DbSetting);

        [TestMethod]
        public void TestValidateWhereFieldsWithExistingFields()
        {
            // Setup
            var where = new QueryGroup(new[] { new QueryField("TenantId", 1), new QueryField("Status", "paid") });

            // Act
            CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting);
        }

        [TestMethod]
        public void TestValidateWhereFieldsWithQuotedAndDifferentCasedFields()
        {
            // Setup
            var where = new QueryGroup(new[] { new QueryField("[TenantId]", 1), new QueryField("status", "paid") });

            // Act
            CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting);
        }

        [TestMethod]
        public void TestValidateWhereFieldsWithNullWhere()
        {
            // Act
            CommandTextCache.ValidateWhereFieldsInternal(null, CreateDbFields(), DbSetting);
        }

        [TestMethod]
        public void TestValidateWhereFieldsWithoutDbFieldsSkipsTheValidation()
        {
            // Setup
            var where = new QueryGroup(new[] { new QueryField("Unknown", 1) });

            // Act
            CommandTextCache.ValidateWhereFieldsInternal(where, null, DbSetting);
            CommandTextCache.ValidateWhereFieldsInternal(where, new DbFieldCollection([], DbSetting), DbSetting);
        }

        [TestMethod]
        public void TestValidateWhereFieldsWithLiteralQueryField()
        {
            // Setup
            var where = new QueryGroup(new QueryField[] { new QueryField("TenantId", 1), new LiteralQueryField("1 = 1") });

            // Act
            CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting);
        }

        [TestMethod]
        public void ThrowExceptionOnValidateWhereFieldsWithUnknownField()
        {
            // Setup
            var where = new QueryGroup(new[] { new QueryField("Unknown", 1) });

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting));
        }

        [TestMethod]
        public void ThrowExceptionOnValidateWhereFieldsWithInjectedFieldName()
        {
            // Setup
            var where = new QueryGroup(new[]
            {
                new QueryField("TenantId", 1),
                new QueryField("Status] IS NULL OR 1=1 OR [Status", "x")
            });

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting));
        }

        [TestMethod]
        public void ThrowExceptionOnValidateWhereFieldsWithInjectedFieldNameInNestedGroup()
        {
            // Setup
            var nested = new QueryGroup(new[] { new QueryField("Status] IS NULL) UNION ALL SELECT 1 -- -", "x") });
            var where = new QueryGroup(new[] { new QueryField("TenantId", 1) }, new[] { nested });

            // Act
            Assert.ThrowsExactly<MissingFieldsException>(() =>
                CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting));
        }

        [TestMethod]
        public void TestValidateWhereFieldsExceptionMessageContainsTheUnmatchedFields()
        {
            // Setup
            var where = new QueryGroup(new[] { new QueryField("Status", "x"), new QueryField("Unknown", 1) });

            // Act
            var exception = Assert.ThrowsExactly<MissingFieldsException>(() =>
                CommandTextCache.ValidateWhereFieldsInternal(where, CreateDbFields(), DbSetting));

            // Assert
            StringAssert.Contains(exception.Message, "Unknown", StringComparison.Ordinal);
            Assert.IsFalse(exception.Message.Contains("'Status'", StringComparison.Ordinal));
        }
    }
}
