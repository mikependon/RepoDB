#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace RepoDb.UnitTests.Mappers
{
    /// <summary>
    /// Two different types can have the same <see cref="object.GetHashCode"/> (issue #1412). A real collision cannot be produced
    /// on demand, so these tests use a <see cref="TypeDelegator"/> that reports the hashcode of another type.
    /// </summary>
    [TestClass]
    public class TypeHashCodeCollisionTest
    {
        [TestInitialize]
        public void Initialize()
        {
            Cleanup();
        }

        [TestCleanup]
        public void Cleanup()
        {
            ClassMappedNameCache.Flush();
            ClassMapper.Clear();
            PropertyMappedNameCache.Flush();
            PropertyMapper.Clear();
        }

        #region SubClasses

        private class CollisionTestClassA
        {
            public int Id { get; set; }
        }

        private class CollisionTestClassB
        {
            public int Id { get; set; }
        }

        private sealed class SameHashCodeType : TypeDelegator
        {
            private readonly int hashCode;

            public SameHashCodeType(Type type,
                Type hashCodeOf)
                : base(type)
            {
                hashCode = hashCodeOf.GetHashCode();
            }

            public override int GetHashCode() => hashCode;

            public override bool Equals(object o) => ReferenceEquals(this, o);
        }

        #endregion

        #region Methods

        [TestMethod]
        public void TestClassMapperAddOfTypeWithSameHashCode()
        {
            // Setup
            var type = new SameHashCodeType(typeof(CollisionTestClassB), typeof(CollisionTestClassA));
            ClassMapper.Add<CollisionTestClassA>("[dbo].[TableA]");

            // Act
            ClassMapper.Add(type, "[dbo].[TableB]");

            // Assert
            Assert.AreEqual("[dbo].[TableA]", ClassMapper.Get<CollisionTestClassA>(), StringComparer.Ordinal);
            Assert.AreEqual("[dbo].[TableB]", ClassMapper.Get(type), StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestClassMappedNameCacheOfTypeWithSameHashCode()
        {
            // Setup
            var type = new SameHashCodeType(typeof(CollisionTestClassB), typeof(CollisionTestClassA));
            ClassMapper.Add<CollisionTestClassA>("[dbo].[TableA]");

            // Act
            var expected = ClassMappedNameCache.Get<CollisionTestClassA>();
            var actual = ClassMappedNameCache.Get(type);

            // Assert
            Assert.AreEqual("[dbo].[TableA]", expected, StringComparer.Ordinal);
            Assert.AreNotEqual("[dbo].[TableA]", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestPropertyMappedNameCacheOfTypeWithSameHashCode()
        {
            // Setup
            var type = new SameHashCodeType(typeof(CollisionTestClassB), typeof(CollisionTestClassA));
            PropertyMapper.Add<CollisionTestClassA>(e => e.Id, "ColumnA");

            // Act
            var expected = PropertyMappedNameCache.Get<CollisionTestClassA>(e => e.Id);
            var actual = PropertyMappedNameCache.Get(type, typeof(CollisionTestClassB).GetProperty("Id"));

            // Assert
            Assert.AreEqual("ColumnA", expected, StringComparer.Ordinal);
            Assert.AreEqual("Id", actual, StringComparer.Ordinal);
        }

        [TestMethod]
        public void TestTypeKeyEquality()
        {
            // Setup
            var type = new SameHashCodeType(typeof(CollisionTestClassB), typeof(CollisionTestClassA));
            var property = typeof(CollisionTestClassA).GetProperty("Id");

            // Assert
            Assert.AreEqual(new TypeKey(typeof(CollisionTestClassA)), new TypeKey(typeof(CollisionTestClassA)));
            Assert.AreEqual(new TypeKey(typeof(CollisionTestClassA), property), new TypeKey(typeof(CollisionTestClassA), property));
            Assert.AreNotEqual(new TypeKey(typeof(CollisionTestClassA)), new TypeKey(type));
            Assert.AreNotEqual(new TypeKey(typeof(CollisionTestClassA), property), new TypeKey(type, property));
            Assert.AreNotEqual(new TypeKey(typeof(CollisionTestClassA)), new TypeKey(typeof(CollisionTestClassA), property));
        }

        #endregion
    }
}
