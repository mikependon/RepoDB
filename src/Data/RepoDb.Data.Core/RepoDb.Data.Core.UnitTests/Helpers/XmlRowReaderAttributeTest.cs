#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data.Helpers;
using RepoDb.Data;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the attributes of the rows of an XML file.
    /// </summary>
    [TestClass]
    public class XmlRowReaderAttributeTest
    {
        #region Private Variables

        private readonly TempFiles _files = new TempFiles();

        #endregion

        #region Public Methods

        /// <summary>
        /// Deletes the temporary files.
        /// </summary>
        [TestCleanup]
        public void Cleanup() =>
            _files.Dispose();

        /// <summary>
        /// Test: Read cells reads the attributes before the elements.
        /// </summary>
        [TestMethod]
        public void ReadCells_ReadsTheAttributesBeforeTheElements()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"><Name>Ann</Name></row></r>");
            using var reader = new XmlRowReader(path);

            // Act
            var cells = reader.ReadCells();
            var result = string.Join(",",
                cells.Select(cell => cell.Key + "=" + cell.Value));

            // Assert
            Assert.AreEqual("Id=1,Name=Ann",
                result);
        }

        /// <summary>
        /// Test: Read cells reads the attributes of a self closing row.
        /// </summary>
        [TestMethod]
        public void ReadCells_ReadsTheAttributesOfASelfClosingRow()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"/></r>");
            using var reader = new XmlRowReader(path);

            // Act
            var cells = reader.ReadCells();
            var result = string.Join(",",
                cells.Select(cell => cell.Key + "=" + cell.Value));

            // Assert
            Assert.AreEqual("Id=1",
                result);
        }

        /// <summary>
        /// Test: Read cells prefers the attribute over an element.
        /// </summary>
        [TestMethod]
        public void ReadCells_PrefersTheAttributeOverAnElement()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"><id>2</id></row></r>");
            using var reader = new XmlRowReader(path);

            // Act
            var cells = reader.ReadCells();
            var result = string.Join(",",
                cells.Select(cell => cell.Key + "=" + cell.Value));

            // Assert
            Assert.AreEqual("Id=1",
                result);
        }

        /// <summary>
        /// Test: Read cells skips namespace declarations and xsi attributes.
        /// </summary>
        [TestMethod]
        public void ReadCells_SkipsNamespaceDeclarationsAndXsiAttributes()
        {
            // Setup
            var path = _files.Write("<r><row xmlns=\"urn:a\" xmlns:b=\"urn:b\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:type=\"t\" Id=\"1\"/></r>");
            using var reader = new XmlRowReader(path);

            // Act
            var cells = reader.ReadCells();
            var result = string.Join(",",
                cells.Select(cell => cell.Key + "=" + cell.Value));

            // Assert
            Assert.AreEqual("Id=1",
                result);
        }

        /// <summary>
        /// Test: Read cells async reads the attributes.
        /// </summary>
        [TestMethod]
        public async Task ReadCellsAsync_ReadsTheAttributes()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"><Name>Ann</Name></row></r>");
            using var reader = new XmlRowReader(path);

            // Act
            var cells = await reader.ReadCellsAsync(CancellationToken.None);
            var result = string.Join(",",
                cells.Select(cell => cell.Key + "=" + cell.Value));

            // Assert
            Assert.AreEqual("Id=1,Name=Ann",
                result);
        }

        /// <summary>
        /// Test: Read cells reads the next row after a self closing row.
        /// </summary>
        [TestMethod]
        public void ReadCells_ReadsTheNextRowAfterASelfClosingRow()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"/><row Id=\"2\"/></r>");
            using var reader = new XmlRowReader(path);
            reader.ReadCells();

            // Act
            var cells = reader.ReadCells();

            // Assert
            Assert.AreEqual("2",
                cells[0].Value);
        }

        /// <summary>
        /// Test: Read columns from xml lists the attributes.
        /// </summary>
        [TestMethod]
        public void ReadColumnsFromXml_ListsTheAttributes()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"/></r>");

            // Act
            var columns = new FakeDbConnection().ReadColumnsFromXml(path);
            var result = string.Join(",",
                columns);

            // Assert
            Assert.AreEqual("Id",
                result);
        }

        /// <summary>
        /// Test: Read columns of the import lists the attributes.
        /// </summary>
        [TestMethod]
        public void ReadColumns_OfTheImportListsTheAttributes()
        {
            // Setup
            var path = _files.Write("<r><row Id=\"1\"/></r>");

            // Act
            var columns = XmlHelper.ReadColumns(path);
            var result = string.Join(",",
                columns);

            // Assert
            Assert.AreEqual("Id",
                result);
        }

        #endregion
    }
}
