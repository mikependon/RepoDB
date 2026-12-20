#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.SqlServer.IntegrationTests.Setup;

namespace RepoDb.Data.SqlServer.IntegrationTests
{
    /// <summary>
    /// Feeds the readers of <c>ReadDataFrom*</c> to the bulk insert of SQL Server.
    /// </summary>
    [TestClass]
    public class ReadDataFromBulkInsertTest
    {
        #region Private Variables

        private readonly string _path = Path.Combine(Path.GetTempPath(),
            "repodb_read_" + Guid.NewGuid().ToString("N"));

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates the databases and the table.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            Database.Initialize();
            Database.Cleanup();
            Helper.ExecuteOnTarget("CREATE TABLE [dbo].[FileRow] ([Id] INT NOT NULL, [Born] DATE NULL, [Price] DECIMAL(18, 2) NULL, [Active] BIT NULL);");
        }

        /// <summary>
        /// Drops the table and deletes the file.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            Database.Cleanup();
            File.Delete(_path);
        }

        /// <summary>
        /// Test: the rows of a CSV file are bulk inserted.
        /// </summary>
        [TestMethod]
        public void BulkInsert_LoadsTheRowsOfACsvFile()
        {
            // Setup
            File.WriteAllText(_path,
                "Id,Born,Price,Active\n1,2026-01-02,1.50,true\n2,,,\n");
            using var connection = new SqlConnection(Database.ConnectionStringForTarget);
            using var reader = connection.ReadDataFromCsv(_path);

            // Act
            connection.BulkInsert("FileRow",
                reader);

            // Assert
            AssertLoaded();
        }

        /// <summary>
        /// Test: the rows of a JSON file are bulk inserted.
        /// </summary>
        [TestMethod]
        public async Task BulkInsertAsync_LoadsTheRowsOfAJsonFile()
        {
            // Setup
            File.WriteAllText(_path,
                "[{\"Id\":1,\"Born\":\"2026-01-02\",\"Price\":1.50,\"Active\":true},{\"Id\":2}]");
            using var connection = new SqlConnection(Database.ConnectionStringForTarget);
            using var reader = await connection.ReadDataFromJsonAsync(_path);

            // Act
            await connection.BulkInsertAsync("FileRow",
                reader);

            // Assert
            AssertLoaded();
        }

        /// <summary>
        /// Test: the rows of an XML file are bulk inserted.
        /// </summary>
        [TestMethod]
        public void BulkInsert_LoadsTheRowsOfAnXmlFile()
        {
            // Setup
            File.WriteAllText(_path,
                "<r><x><Id>1</Id><Born>2026-01-02</Born><Price>1.50</Price><Active>true</Active></x><x><Id>2</Id></x></r>");
            using var connection = new SqlConnection(Database.ConnectionStringForTarget);
            using var reader = connection.ReadDataFromXml(_path);

            // Act
            connection.BulkInsert("FileRow",
                reader);

            // Assert
            AssertLoaded();
        }

        /// <summary>
        /// Test: the attributes of an XML file are imported.
        /// </summary>
        [TestMethod]
        public void ImportDataFromXml_LoadsTheAttributesOfARow()
        {
            // Setup
            File.WriteAllText(_path,
                "<r><x Id=\"1\" Born=\"2026-01-02\" Price=\"1.50\"><Active>true</Active></x><x Id=\"2\"/></r>");
            using var connection = new SqlConnection(Database.ConnectionStringForTarget);

            // Act
            connection.ImportDataFromXml("FileRow",
                _path);

            // Assert
            AssertLoaded();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Asserts the two rows of the table.
        /// </summary>
        private static void AssertLoaded()
        {
            var count = Helper.Read(Database.ConnectionStringForTarget,
                "SELECT [Id] FROM [dbo].[FileRow] WHERE ([Id] = 1 AND [Born] = '2026-01-02' AND [Price] = 1.50 AND [Active] = 1) OR ([Id] = 2 AND [Born] IS NULL AND [Price] IS NULL AND [Active] IS NULL)").Count;
            Assert.AreEqual(2,
                count);
        }

        #endregion
    }
}
