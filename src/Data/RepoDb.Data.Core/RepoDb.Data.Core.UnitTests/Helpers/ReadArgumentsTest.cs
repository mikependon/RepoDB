#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data.Helpers;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the argument validation of the reading operations.
    /// </summary>
    [TestClass]
    public class ReadArgumentsTest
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
        /// Test: Validate throws if the connection is null.
        /// </summary>
        [TestMethod]
        public void Validate_ThrowsIfTheConnectionIsNull()
        {
            // Setup
            var path = _files.Write("A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ReadArguments.Validate(null,
                path));
        }

        /// <summary>
        /// Test: Validate throws if the file name is null.
        /// </summary>
        [TestMethod]
        public void Validate_ThrowsIfTheFileNameIsNull()
        {
            // Setup
            var path = _files.Write("A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentNullException>(() => ReadArguments.Validate(connection,
                null));
        }

        /// <summary>
        /// Test: Validate throws if the separator is a quote.
        /// </summary>
        [TestMethod]
        public void Validate_ThrowsIfTheSeparatorIsAQuote()
        {
            // Setup
            var path = _files.Write("A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentException>(() => ReadArguments.Validate(connection,
                path,
                '"'));
        }

        /// <summary>
        /// Test: Validate throws if the sample is negative.
        /// </summary>
        [TestMethod]
        public void Validate_ThrowsIfTheSampleIsNegative()
        {
            // Setup
            var path = _files.Write("A");
            var connection = new FakeDbConnection();

            // Act/Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => ReadArguments.Validate(connection,
                path,
                (int?)-1));
        }

        /// <summary>
        /// Test: Validate accepts an existing file.
        /// </summary>
        [TestMethod]
        public void Validate_AcceptsAnExistingFile()
        {
            // Setup
            var path = _files.Write("A");
            var connection = new FakeDbConnection();

            // Act/Assert
            ReadArguments.Validate(connection,
                path,
                (int?)null);
        }

        #endregion
    }
}
