#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Reflection;

namespace RepoDb
{
    /// <summary>
    /// A key that is being used by the type-based caches and mappers. Unlike the hashcode of the type, two different types
    /// (or two different properties) never share the same key.
    /// </summary>
    internal readonly struct TypeKey : IEquatable<TypeKey>
    {
        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="TypeKey"/> object for a type.
        /// </summary>
        /// <param name="type">The target type.</param>
        public TypeKey(Type type)
        {
            Type = type;
            PropertyName = null;
            PropertyType = null;
        }

        /// <summary>
        /// Creates a new instance of <see cref="TypeKey"/> object for a property of a data entity.
        /// </summary>
        /// <param name="entityType">The type of the data entity.</param>
        /// <param name="propertyInfo">The instance of <see cref="PropertyInfo"/>.</param>
        public TypeKey(Type entityType,
            PropertyInfo propertyInfo)
        {
            Type = entityType;
            PropertyName = propertyInfo.Name;
            PropertyType = propertyInfo.PropertyType;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the type (or the type of the data entity) of the key.
        /// </summary>
        public Type Type { get; }

        /// <summary>
        /// Gets the name of the property, or null if the key is for a type.
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Gets the type of the property, or null if the key is for a type.
        /// </summary>
        public Type PropertyType { get; }

        #endregion

        #region Equality and comparers

        /// <summary>
        /// Compares the type, the property name and the property type of the two keys.
        /// </summary>
        /// <param name="other">The other key.</param>
        /// <returns>True if the two keys are for the same type or the same property.</returns>
        public bool Equals(TypeKey other) =>
            Equals(Type, other.Type) &&
            string.Equals(PropertyName, other.PropertyName, StringComparison.Ordinal) &&
            Equals(PropertyType, other.PropertyType);

        /// <summary>
        /// Compares the current key with another object.
        /// </summary>
        /// <param name="obj">The other object.</param>
        /// <returns>True if the object is a <see cref="TypeKey"/> for the same type or the same property.</returns>
        public override bool Equals(object obj) =>
            obj is TypeKey other && Equals(other);

        /// <summary>
        /// Returns the hashcode of the key. It is only used to find the bucket; the equality is decided by <see cref="Equals(TypeKey)"/>.
        /// </summary>
        /// <returns>The hashcode of the key.</returns>
        public override int GetHashCode() =>
            HashCode.Combine(Type, PropertyName, PropertyType);

        #endregion
    }
}
