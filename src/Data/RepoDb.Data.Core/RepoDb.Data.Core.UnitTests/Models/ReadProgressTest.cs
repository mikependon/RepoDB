#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Models;

namespace RepoDb.Data.Core.UnitTests.Models
{
    /// <summary>
    /// Tests of the progress of a read.
    /// </summary>
    [TestClass]
    public class ReadProgressTest
    {
        #region Public Methods

        /// <summary>
        /// Test: Row count is zero by default.
        /// </summary>
        [TestMethod]
        public void RowCount_IsZeroByDefault()
        {
            // Setup
            var progress = new ReadProgress();

            // Act
            var result = progress.RowCount;

            // Assert
            Assert.AreEqual(0L,
                result);
        }

        /// <summary>
        /// Test: Start is not set by default.
        /// </summary>
        [TestMethod]
        public void Start_IsNotSetByDefault()
        {
            // Setup
            var progress = new ReadProgress();

            // Act
            var result = progress.Start;

            // Assert
            Assert.AreEqual(default,
                result);
        }

        #endregion
    }
}
