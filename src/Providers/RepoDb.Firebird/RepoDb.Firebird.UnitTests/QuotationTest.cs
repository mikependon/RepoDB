#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FirebirdSql.Data.FirebirdClient;
using RepoDb.Extensions;

namespace RepoDb.Firebird.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseFirebird();
        }

        #region AsQuoted

        [TestMethod]
        public void TestFirebirdQuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " Field ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "\"Field\"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "\" Field \"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " \" Field \" ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestFirebirdQuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " \" Field \" ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "\" Field \"".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = " Field ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestFirebirdQuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsField(setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestFirebirdQuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<FbConnection>();
            var queryField = new QueryField("Status\" IS NULL OR 1=1 OR \"Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\" = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
