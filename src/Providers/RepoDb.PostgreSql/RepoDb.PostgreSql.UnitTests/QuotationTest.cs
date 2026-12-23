#region Copyright Attributions

// Copyright (c) 2019 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Npgsql;
using RepoDb.Extensions;

namespace RepoDb.PostgreSql.UnitTests
{
    [TestClass]
    public class QuotationTest
    {
        [TestInitialize]
        public void Initialize()
        {
            GlobalConfiguration
                .Setup()
                .UsePostgreSql();
        }

        #region AsQuoted

        [TestMethod]
        public void TestPostgreSqlQuotationForQuotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " Field ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForQuotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " Field ".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForQuotedForPreQuoted()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "\"Field\"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\"Field\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForQuotedForPreQuotedWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "\" Field \"".AsQuoted(setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForQuotedForPreQuotedWithSpaceAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " \" Field \" ".AsQuoted(true, setting);

            // Assert
            Assert.AreEqual("\" Field \"", result, StringComparer.Ordinal);
        }

        #endregion

        #region AsUnquoted

        [TestMethod]
        public void TestPostgreSqlQuotationForUnquotedAndTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " \" Field \" ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForUnquotedNonTrimmed()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "\" Field \"".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForUnquotedForPlain()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "Field".AsUnquoted(setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForUnquotedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " Field ".AsUnquoted(setting);

            // Assert
            Assert.AreEqual(" Field ", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForUnquotedAndTrimmedForPlainWithSpace()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = " Field ".AsUnquoted(true, setting);

            // Assert
            Assert.AreEqual("Field", result, StringComparer.Ordinal);
        }

        #endregion

        #region Injection (GHSA-jh44-px84-vfc5)

        [TestMethod]
        public void TestPostgreSqlQuotationForHostileFieldNameEscapesClosingQuote()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsQuoted(true, true, setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForHostileFieldNameAsField()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();

            // Act
            var result = "Status\" IS NULL OR 1=1 OR \"Status".AsField(setting);

            // Assert
            Assert.AreEqual("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\"", result, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPostgreSqlQuotationForHostileFieldNameInQueryField()
        {
            // Setup
            var setting = DbSettingMapper.Get<NpgsqlConnection>();
            var queryField = new QueryField("Status\" IS NULL OR 1=1 OR \"Status", "x");

            // Act
            var result = queryField.GetString(0, setting);

            // Assert
            Assert.IsTrue(result.StartsWith("\"Status\"\" IS NULL OR 1=1 OR \"\"Status\" = ", StringComparison.Ordinal), result);
        }

        #endregion
    }
}
