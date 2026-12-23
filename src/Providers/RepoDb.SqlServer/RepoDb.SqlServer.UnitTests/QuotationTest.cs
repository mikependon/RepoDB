#region Copyright Attributions

// Copyright (c) 2019 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Extensions;

namespace RepoDb.SqlServer.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseSqlServer();
        }

        #region AsQuoted

        [TestMethod]
        public void TestSqlServerQuotationForQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "Field".AsQuoted(trim: true, setting);

            // Assert
            Assert.AreEqual("[Field]", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " Field ".AsQuoted(trim: true, setting);

            // Assert
            Assert.AreEqual("[Field]", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("[ Field ]", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "[Field]".AsQuoted(setting);

            // Assert
            Assert.AreEqual("[Field]", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "[ Field ]".AsQuoted(setting);

            // Assert
            Assert.AreEqual("[ Field ]", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " [ Field ] ".AsQuoted(trim: true, setting);

            // Assert
            Assert.AreEqual("[ Field ]", result, System.StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestSqlServerQuotationForUnquoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "[Field]".AsUnquoted(trim: true, setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " [ Field ] ".AsUnquoted(trim: true, setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "[ Field ]".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = " Field ".AsUnquoted(trim: true, setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestSqlServerQuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "Status] IS NULL OR 1=1 OR [Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status]", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();

            // Act
            var result = "Status] IS NULL OR 1=1 OR [Status".AsField(setting);

            // Assert
            Assert.AreEqual("[Status]] IS NULL OR 1=1 OR [Status]", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSqlServerQuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<SqlConnection>();
            var queryField = new QueryField("Status] IS NULL OR 1=1 OR [Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("[Status]] IS NULL OR 1=1 OR [Status] = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
