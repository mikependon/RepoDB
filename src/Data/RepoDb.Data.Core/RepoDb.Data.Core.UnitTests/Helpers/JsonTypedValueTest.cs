#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the typed values of a JSON file.
    /// </summary>
    [TestClass]
    public class JsonTypedValueTest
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
        /// Test: Read data from json keeps an object with a value and another name.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_KeepsAnObjectWithAValueAndAnotherName()
        {
            // Setup
            var path = _files.Write("[{\"Tag\":{\"value\":5,\"unit\":\"kg\"}}]");
            using var reader = new FakeDbConnection().ReadDataFromJson(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("{\"value\":5,\"unit\":\"kg\"}",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json keeps an object with only a value.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_KeepsAnObjectWithOnlyAValue()
        {
            // Setup
            var path = _files.Write("[{\"Tag\":{\"value\":5}}]");
            using var reader = new FakeDbConnection().ReadDataFromJson(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("{\"value\":5}",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json keeps an object with a third property.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_KeepsAnObjectWithAThirdProperty()
        {
            // Setup
            var path = _files.Write("[{\"Tag\":{\"type\":\"a\",\"value\":5,\"x\":1}}]");
            using var reader = new FakeDbConnection().ReadDataFromJson(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("{\"type\":\"a\",\"value\":5,\"x\":1}",
                reader.GetValue(0));
        }

        /// <summary>
        /// Test: Read data from json unwraps a typed value.
        /// </summary>
        [TestMethod]
        public void ReadDataFromJson_UnwrapsATypedValue()
        {
            // Setup
            var path = _files.Write("[{\"Tag\":{\"type\":\"Int32\",\"value\":1}}]");
            using var reader = new FakeDbConnection().ReadDataFromJson(path);

            // Act
            reader.Read();

            // Assert
            Assert.AreEqual("1",
                reader.GetValue(0));
        }

        #endregion
    }
}
