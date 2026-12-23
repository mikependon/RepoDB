#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Oracle.ManagedDataAccess.Client;
using RepoDb.Extensions;

namespace RepoDb.Oracle.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseOracle();
        }

        #region AsQuoted

        [TestMethod]
        public void TestOracleQuotationForQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "Field".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " Field ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "\"Field\"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "\" Field \"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " \" Field \" ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestOracleQuotationForUnquoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "\"Field\"".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " \" Field \" ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "\" Field \"".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = " Field ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestOracleQuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsField(setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestOracleQuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<OracleConnection>();
            var queryField = new QueryField("Status\" IS NULL OR 1=1 OR \"Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\" = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
