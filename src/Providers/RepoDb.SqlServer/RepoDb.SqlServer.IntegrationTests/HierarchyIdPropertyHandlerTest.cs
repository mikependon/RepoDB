#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Types;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.SqlServer.IntegrationTests.Models;
using RepoDb.SqlServer.IntegrationTests.Setup;
using System.Linq;

namespace RepoDb.SqlServer.IntegrationTests
{
    /// <summary>
    /// Verifies the <c>hierarchyid</c> property handler and the spatial parameters.
    /// </summary>
    [TestClass]
    public class HierarchyIdPropertyHandlerTest
    {
        [TestInitialize]
        public void Initialize() =>
            Database.Initialize();

        [TestCleanup]
        public void Cleanup()
        {
            using var connection = new SqlConnection(Database.ConnectionString);
            connection.ExecuteNonQuery("DROP TABLE IF EXISTS [dbo].[HierarchyIdSample]");
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdPropertyHandlerReadsThePath()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            var result = connection.Query<HierarchyIdTextEntity>(new QueryField("Node", "/1/1/"));

            // Assert
            Assert.AreEqual("/1/1/", result.Single().Node);
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdPropertyHandlerWritesThePath()
        {
            // Setup
            using var connection = CreateConnection();

            // Act
            connection.Insert(new HierarchyIdTextEntity { Node = "/4/", Name = "Fourth" });

            // Assert
            Assert.AreEqual("Fourth", connection.ExecuteScalar<string>("SELECT [Name] FROM [dbo].[HierarchyIdSample] WHERE [Node] = '/4/'"));
        }

        [TestMethod]
        public void TestSqlConnectionHierarchyIdPropertyHandlerKeepsThePathAfterInsert()
        {
            // Setup
            using var connection = CreateConnection();
            var entity = new HierarchyIdTextEntity { Node = "/4/", Name = "Fourth" };

            // Act
            connection.Insert(entity);

            // Assert
            Assert.AreEqual("/4/", entity.Node);
        }

        [TestMethod]
        public void TestSqlConnectionGeographyParameterIsAccepted()
        {
            // Setup
            using var connection = CreateConnection();
            var point = SqlGeography.Point(1, 2, 4326);

            // Act
            var result = connection.ExecuteScalar<int>("SELECT @Point.STSrid", new { Point = point });

            // Assert
            Assert.AreEqual(4326, result);
        }

        [TestMethod]
        public void TestSqlConnectionGeometryParameterIsAccepted()
        {
            // Setup
            using var connection = CreateConnection();
            var point = SqlGeometry.Point(1, 2, 0);

            // Act
            var result = connection.ExecuteScalar<double>("SELECT @Point.STX", new { Point = point });

            // Assert
            Assert.AreEqual(1d, result);
        }

        private static SqlConnection CreateConnection()
        {
            var connection = new SqlConnection(Database.ConnectionString);
            connection.EnsureOpen();
            connection.ExecuteNonQuery(@"DROP TABLE IF EXISTS [dbo].[HierarchyIdSample];
                CREATE TABLE [dbo].[HierarchyIdSample] ([Node] HIERARCHYID NOT NULL PRIMARY KEY, [Name] NVARCHAR(100) NULL);
                INSERT INTO [dbo].[HierarchyIdSample] ([Node], [Name]) VALUES ('/1/1/', 'Child');");
            return connection;
        }
    }
}
