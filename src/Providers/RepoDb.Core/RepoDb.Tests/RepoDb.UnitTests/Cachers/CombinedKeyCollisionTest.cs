#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepoDb.Interfaces;
using RepoDb.UnitTests.CustomObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace RepoDb.UnitTests.Cachers
{
    /// <summary>
    /// Covers issue #1412: the caches with a combined key must not share an entry when two keys have the same hashcode.
    /// </summary>
    [TestClass]
    public class CombinedKeyCollisionTest
    {
        [TestInitialize]
        public void Initialize()
        {
            DbSettingMapper.Add<TableDbConnection>(new CustomDbSetting(), true);
            DbHelperMapper.Add<TableDbConnection>(new TableDbHelper(), true);
            DbFieldCache.Flush();
        }

        [TestCleanup]
        public void Cleanup()
        {
            DbFieldCache.Flush();
        }

        #region SubClasses

        private class TableDbConnection : CustomDbConnection { }

        /// <summary>
        /// Returns a single field named after the table.
        /// </summary>
        private class TableDbHelper : CustomDbHelper, IDbHelper
        {
            public new IEnumerable<DbField> GetFields(IDbConnection connection,
                string tableName,
                IDbTransaction transaction = null) =>
                new[] { new DbField(string.Concat(tableName, "Id"), true, false, false, typeof(int), null, null, null, null) };
        }

        /// <summary>
        /// An item whose hashcode is always the same.
        /// </summary>
        private sealed class SameHashCodeItem(string name) : IEquatable<SameHashCodeItem>
        {
            public string Name { get; } = name;

            public bool Equals(SameHashCodeItem other) => other is not null && Name == other.Name;

            public override bool Equals(object obj) => Equals(obj as SameHashCodeItem);

            public override int GetHashCode() => 1;
        }

        #endregion

        #region Methods

        [TestMethod]
        public void TestDbFieldCacheWithTwoTablesWithTheSameKeyHashCode()
        {
            // Setup
            var connection = new TableDbConnection();
            var (tableA, tableB) = FindTableNamesWithTheSameKeyHashCode(connection);

            // Act
            var fieldsA = DbFieldCache.Get(connection, tableA, null);
            var fieldsB = DbFieldCache.Get(connection, tableB, null);

            // Assert
            Assert.AreEqual(string.Concat(tableA, "Id"), fieldsA.GetItems().Single().Name, StringComparer.Ordinal);
            Assert.AreEqual(string.Concat(tableB, "Id"), fieldsB.GetItems().Single().Name, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestSequenceKeyEquality()
        {
            // Assert
            Assert.AreEqual(new SequenceKey<string>(["A", "B"]), new SequenceKey<string>(new List<string> { "A", "B" }));
            Assert.AreEqual(new SequenceKey<string>(null), new SequenceKey<string>([]));
            Assert.AreNotEqual(new SequenceKey<string>(["A", "B"]), new SequenceKey<string>(["B", "A"]));
            Assert.AreNotEqual(new SequenceKey<string>(["A"]), new SequenceKey<string>(["A", "B"]));
        }

        [TestMethod]
        public void TestSequenceKeyWithItemsWithTheSameHashCode()
        {
            // Setup
            var keyA = new SequenceKey<SameHashCodeItem>([new SameHashCodeItem("A")]);
            var keyB = new SequenceKey<SameHashCodeItem>([new SameHashCodeItem("B")]);

            // Assert
            Assert.AreEqual(keyA.GetHashCode(), keyB.GetHashCode());
            Assert.AreNotEqual(keyA, keyB);
            Assert.AreEqual(keyA, new SequenceKey<SameHashCodeItem>([new SameHashCodeItem("A")]));
        }

        [TestMethod]
        public void TestSequenceKeyCopiesTheItems()
        {
            // Setup
            var items = new[] { "A", "B" };
            var key = new SequenceKey<string>(items);

            // Act
            items[0] = "C";

            // Assert
            Assert.AreEqual(new SequenceKey<string>(["A", "B"]), key);
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Generates table names until two of them give the same hashcode for the key of <see cref="DbFieldCache"/>: with a 32-bit
        /// hashcode this takes about 80,000 names.
        /// </summary>
        private static (string, string) FindTableNamesWithTheSameKeyHashCode(IDbConnection connection)
        {
            var names = new Dictionary<int, string>();
            for (var index = 0; index < 10_000_000; index++)
            {
                var name = string.Concat("Table", index.ToString());
                var hashCode = DbFieldCache.GetKey(connection, name).GetHashCode();
                if (names.TryGetValue(hashCode, out var existing))
                {
                    return (existing, name);
                }
                names.Add(hashCode, name);
            }
            throw new InvalidOperationException("No two table names with the same hashcode were found.");
        }

        #endregion
    }
}
