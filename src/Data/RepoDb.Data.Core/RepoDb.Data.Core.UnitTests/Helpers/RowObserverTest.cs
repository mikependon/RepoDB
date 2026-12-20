#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Data.Core.UnitTests.CustomObjects;
using RepoDb.Data.Helpers;
using RepoDb.Data.Interfaces;
using RepoDb.Data.Models;

namespace RepoDb.Data.Core.UnitTests.Helpers
{
    /// <summary>
    /// Tests of the observer of the rows.
    /// </summary>
    [TestClass]
    public class RowObserverTest
    {
        #region Public Methods

        /// <summary>
        /// Test: Observe returns the values without interceptors.
        /// </summary>
        [TestMethod]
        public void Observe_ReturnsTheValuesWithoutInterceptors()
        {
            // Setup
            var names = new[] { "V" };
            var calls = 0;
            var observer = new RowObserver(null,
                progress => calls++);

            // Act
            var result = observer.Observe(new object[] { "a" },
                names);

            // Assert
            Assert.AreEqual("a",
                result[0]);
        }

        /// <summary>
        /// Test: Observe does not report before the interval.
        /// </summary>
        [TestMethod]
        public void Observe_DoesNotReportBeforeTheInterval()
        {
            // Setup
            var names = new[] { "V" };
            var calls = 0;
            var observer = new RowObserver(null,
                progress => calls++);

            // Act
            for (var i = 0; i < RowObserver.ProgressInterval - 1; i++)
            {
                observer.Observe(new object[] { "a" },
                    names);
            }

            // Assert
            Assert.AreEqual(0,
                calls);
        }

        /// <summary>
        /// Test: Observe reports at the interval.
        /// </summary>
        [TestMethod]
        public void Observe_ReportsAtTheInterval()
        {
            // Setup
            var names = new[] { "V" };
            var calls = 0;
            var observer = new RowObserver(null,
                progress => calls++);

            // Act
            for (var i = 0; i < RowObserver.ProgressInterval; i++)
            {
                observer.Observe(new object[] { "a" },
                    names);
            }

            // Assert
            Assert.AreEqual(1,
                calls);
        }

        /// <summary>
        /// Test: Observe reports the end once.
        /// </summary>
        [TestMethod]
        public void Observe_ReportsTheEndOnce()
        {
            // Setup
            var names = new[] { "V" };
            var calls = 0;
            var observer = new RowObserver(null,
                progress => calls++);

            // Act
            observer.Observe(null,
                names);
            observer.Observe(null,
                names);

            // Assert
            Assert.AreEqual(1,
                calls);
        }

        /// <summary>
        /// Test: Observe runs the interceptors in order.
        /// </summary>
        [TestMethod]
        public void Observe_RunsTheInterceptorsInOrder()
        {
            // Setup
            var names = new[] { "V" };
            var observer = new RowObserver(new[]
            {
                new FuncInterceptor(row =>
                {
                    row[0] = row[0] + "b";
                    return row;
                }),
                new FuncInterceptor(row =>
                {
                    row[0] = row[0] + "c";
                    return row;
                })
            },
                null);

            // Act
            var result = observer.Observe(new object[] { "a" },
                names);

            // Assert
            Assert.AreEqual("abc",
                result[0]);
        }

        /// <summary>
        /// Test: Observe throws if a column is added.
        /// </summary>
        [TestMethod]
        public void Observe_ThrowsIfAColumnIsAdded()
        {
            // Setup
            var names = new[] { "V" };
            var observer = new RowObserver(new[] { new FuncInterceptor(row => row.Add("W",
                typeof(string),
                "x")) },
                null);

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => observer.Observe(new object[] { "a" },
                names));
        }

        /// <summary>
        /// Test: Observe throws if a column is removed.
        /// </summary>
        [TestMethod]
        public void Observe_ThrowsIfAColumnIsRemoved()
        {
            // Setup
            var names = new[] { "V" };
            var observer = new RowObserver(new[] { new FuncInterceptor(row =>
            {
                row.Remove("V");
                return row;
            }) },
                null);

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => observer.Observe(new object[] { "a" },
                names));
        }

        /// <summary>
        /// Test: Observe throws if the interceptor returns null.
        /// </summary>
        [TestMethod]
        public void Observe_ThrowsIfTheInterceptorReturnsNull()
        {
            // Setup
            var names = new[] { "V" };
            var observer = new RowObserver(new[] { new FuncInterceptor(row => null) },
                null);

            // Act/Assert
            Assert.Throws<InvalidOperationException>(() => observer.Observe(new object[] { "a" },
                names));
        }

        /// <summary>
        /// Test: Constructor throws if an interceptor is null.
        /// </summary>
        [TestMethod]
        public void Constructor_ThrowsIfAnInterceptorIsNull()
        {
            // Act/Assert
            Assert.Throws<ArgumentException>(() => new RowObserver(new IDataInterceptor<Row>[] { null },
                null));
        }

        /// <summary>
        /// Test: Intercepts is false without interceptors.
        /// </summary>
        [TestMethod]
        public void Intercepts_IsFalseWithoutInterceptors()
        {
            // Setup
            var names = new[] { "V" };
            var calls = 0;
            var observer = new RowObserver(null,
                progress => calls++);

            // Act
            var result = observer.Intercepts;

            // Assert
            Assert.IsFalse(result);
        }

        #endregion
    }
}
