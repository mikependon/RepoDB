#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data;

namespace RepoDb.Data.Core.UnitTests.Converters
{
    /// <summary>
    /// Tests of the public value converter.
    /// </summary>
    [TestClass]
    public class DataValueConverterTest
    {
        #region Public Methods

        /// <summary>
        /// Test: Convert gives null for an empty text.
        /// </summary>
        [TestMethod]
        public void Convert_GivesNullForAnEmptyText()
        {
            // Setup
            var type = typeof(int?);

            // Act
            var result = DataValueConverter.Convert("",
                type);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Test: Convert gives null for d b null.
        /// </summary>
        [TestMethod]
        public void Convert_GivesNullForDBNull()
        {
            // Setup
            var type = typeof(int);

            // Act
            var result = DataValueConverter.Convert(DBNull.Value,
                type);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Test: Convert keeps an empty text for a string.
        /// </summary>
        [TestMethod]
        public void Convert_KeepsAnEmptyTextForAString()
        {
            // Setup
            var type = typeof(string);

            // Act
            var result = DataValueConverter.Convert("",
                type);

            // Assert
            Assert.AreEqual("",
                result);
        }

        /// <summary>
        /// Test: Convert uses the invariant culture.
        /// </summary>
        [TestMethod]
        public void Convert_UsesTheInvariantCulture()
        {
            // Setup
            var type = typeof(decimal);

            // Act
            var result = DataValueConverter.Convert("1.5",
                type);

            // Assert
            Assert.AreEqual(1.5m,
                result);
        }

        /// <summary>
        /// Test: Convert throws for a fraction into an integer.
        /// </summary>
        [TestMethod]
        public void Convert_ThrowsForAFractionIntoAnInteger()
        {
            // Act/Assert
            Assert.Throws<FormatException>(() => DataValueConverter.Convert("1.5",
                typeof(int)));
        }

        /// <summary>
        /// Test: Convert keeps the value without a type.
        /// </summary>
        [TestMethod]
        public void Convert_KeepsTheValueWithoutAType()
        {
            // Setup
            var value = "a";

            // Act
            var result = DataValueConverter.Convert(value,
                null);

            // Assert
            Assert.AreEqual("a",
                result);
        }

        #endregion
    }
}
