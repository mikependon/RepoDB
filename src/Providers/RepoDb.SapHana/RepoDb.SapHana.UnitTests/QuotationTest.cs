#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sap.Data.Hana;
using RepoDb.Extensions;

namespace RepoDb.SapHana.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseSapHana();
        }

        #region AsQuoted

        [TestMethod]
        public void TestSapHanaQuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " Field ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "\"Field\"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "\" Field \"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " \" Field \" ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, System.StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestSapHanaQuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " \" Field \" ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "\" Field \"".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, System.StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = " Field ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, System.StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestSapHanaQuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsField(setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSapHanaQuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<HanaConnection>();
            var queryField = new QueryField("Status\" IS NULL OR 1=1 OR \"Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\" = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
