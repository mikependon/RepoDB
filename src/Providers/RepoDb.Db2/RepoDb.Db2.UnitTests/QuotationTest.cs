#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using IBM.Data.Db2;
using RepoDb.Extensions;

namespace RepoDb.Db2.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UseDb2();
        }

        #region AsQuoted

        [TestMethod]
        public void TestDb2QuotationForQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "Field".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " Field ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "\"Field\"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "\" Field \"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " \" Field \" ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestDb2QuotationForUnquoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "\"Field\"".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " \" Field \" ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "\" Field \"".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = " Field ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestDb2QuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsField(setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestDb2QuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<DB2Connection>();
            var queryField = new QueryField("Status\" IS NULL OR 1=1 OR \"Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\" = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
