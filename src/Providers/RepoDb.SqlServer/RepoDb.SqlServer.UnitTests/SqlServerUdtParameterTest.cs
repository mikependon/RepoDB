#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Types;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.DbHelpers;
using System;
using System.Data;

namespace RepoDb.SqlServer.Tests.UnitTests
{
    /// <summary>
    /// Verifies the configuration of the parameters of the SQL Server user-defined types.
    /// </summary>
    [TestClass]
    public class SqlServerUdtParameterTest
    {
        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtDbTypeForHierarchyId()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlHierarchyId.Parse("/1/"));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual(SqlDbType.Udt, parameter.SqlDbType);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtTypeNameForHierarchyId()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlHierarchyId.Parse("/1/"));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual("hierarchyid", parameter.UdtTypeName);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtDbTypeForGeography()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlGeography.Point(1, 2, 4326));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual(SqlDbType.Udt, parameter.SqlDbType);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtTypeNameForGeography()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlGeography.Point(1, 2, 4326));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual("geography", parameter.UdtTypeName);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtDbTypeForGeometry()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlGeometry.Point(1, 2, 0));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual(SqlDbType.Udt, parameter.SqlDbType);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSetsUdtTypeNameForGeometry()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlGeometry.Point(1, 2, 0));

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual("geometry", parameter.UdtTypeName);
        }

        [TestMethod]
        public void TestSqlServerDbHelperSendsDbNullForNullHierarchyId()
        {
            // Setup
            var parameter = new SqlParameter("@Value", SqlHierarchyId.Null);

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual(DBNull.Value, parameter.Value);
        }

        [TestMethod]
        public void TestSqlServerDbHelperDoesNotSetUdtForString()
        {
            // Setup
            var parameter = new SqlParameter("@Value", "/1/");

            // Act
            new SqlServerDbHelper().DynamicHandler(parameter, AfterCreateDbParameter);

            // Assert
            Assert.AreEqual(SqlDbType.NVarChar, parameter.SqlDbType);
        }

        private const string AfterCreateDbParameter = "RepoDb.Internal.Compiler.Events[AfterCreateDbParameter]";
    }
}
