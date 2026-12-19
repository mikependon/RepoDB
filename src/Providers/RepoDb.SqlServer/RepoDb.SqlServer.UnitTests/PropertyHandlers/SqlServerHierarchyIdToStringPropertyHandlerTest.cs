#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.SqlServer.Types;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.PropertyHandlers.SqlServer;
using System;

namespace RepoDb.SqlServer.Tests.UnitTests.PropertyHandlers
{
    /// <summary>
    /// Verifies the <c>hierarchyid</c> to <see cref="string"/> property handler.
    /// </summary>
    [TestClass]
    public class SqlServerHierarchyIdToStringPropertyHandlerTest
    {
        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerGetReturnsPath()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Get(SqlHierarchyId.Parse("/1/1/"), null);

            // Assert
            Assert.AreEqual("/1/1/", actual);
        }

        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerGetReturnsNullForNull()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Get(null, null);

            // Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerGetReturnsNullForDbNull()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Get(DBNull.Value, null);

            // Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerGetReturnsNullForNullHierarchyId()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Get(SqlHierarchyId.Null, null);

            // Assert
            Assert.IsNull(actual);
        }

        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerSetReturnsPath()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Set("/1/1/", null);

            // Assert
            Assert.AreEqual("/1/1/", actual);
        }

        [TestMethod]
        public void TestSqlServerHierarchyIdToStringPropertyHandlerSetReturnsNullForNull()
        {
            // Setup
            var handler = new SqlServerHierarchyIdToStringPropertyHandler();

            // Act
            var actual = handler.Set(null, null);

            // Assert
            Assert.IsNull(actual);
        }
    }
}
