#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Extensions;
using RepoDb.UnitTests.CustomObjects;
using System.Data;
using System.Data.SqlTypes;

namespace RepoDb.UnitTests.Others
{
    /// <summary>
    /// Verifies the parameters of values that cannot be converted.
    /// </summary>
    [TestClass]
    public class NotConvertibleParameterTest
    {
        [TestInitialize]
        public void Initialize() =>
            DbSettingMapper.Add<CoverageDbConnection>(new CustomDbSetting(), true);

        [TestCleanup]
        public void Cleanup() =>
            DbSettingMapper.Remove<CoverageDbConnection>();

        [TestMethod]
        public void TestDbCommandCreateParametersKeepsANotConvertibleValueOfAPrimaryKey()
        {
            // Setup
            var connection = new CoverageDbConnection();
            var command = connection.CreateCommand();
            var value = new NotConvertible();
            var dbFields = new DbFieldCollection(new[] { new DbField("Id", true, false, false, typeof(object), null, null, null, null) }, new CustomDbSetting());

            // Act
            command.CreateParameters(new[] { new QueryField("Id", value) }, null, null, dbFields);

            // Assert
            Assert.AreSame(value, ((IDbDataParameter)command.Parameters[0]).Value);
        }

        [TestMethod]
        public void TestConverterToTypeReturnsTheTextOfANotConvertibleSqlType()
        {
            // Setup
            var value = new NullableText();

            // Act
            var actual = Converter.ToType(value, typeof(string));

            // Assert
            Assert.AreEqual("/1/", actual);
        }

        private sealed class NullableText : INullable
        {
            public bool IsNull => false;

            public override string ToString() => "/1/";
        }

        private sealed class NotConvertible
        {
        }
    }
}
