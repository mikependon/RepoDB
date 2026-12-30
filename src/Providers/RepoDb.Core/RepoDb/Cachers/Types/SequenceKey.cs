#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Linq;

namespace RepoDb
{
    /// <summary>
    /// A key that holds a list of items, to be used as a part of a cache key. Two keys are equal if they have the same items in
    /// the same order. A null list and an empty list give the same key.
    /// </summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    internal readonly struct SequenceKey<T> : IEquatable<SequenceKey<T>>
    {
        #region Privates

        private readonly T[] items;
        private readonly int hashCode;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="SequenceKey{T}"/> object. The items are copied.
        /// </summary>
        /// <param name="items">The list of items.</param>
        public SequenceKey(IEnumerable<T> items)
        {
            this.items = items?.ToArray() ?? Array.Empty<T>();
            hashCode = GenerateHashCode(this.items);
        }

        #endregion

        #region Equality and comparers

        /// <summary>
        /// Compares the items of the two keys, in order.
        /// </summary>
        /// <param name="other">The other key.</param>
        /// <returns>True if the two keys have the same items in the same order.</returns>
        public bool Equals(SequenceKey<T> other)
        {
            var itemsA = items ?? Array.Empty<T>();
            var itemsB = other.items ?? Array.Empty<T>();
            if (hashCode != other.hashCode || itemsA.Length != itemsB.Length)
            {
                return false;
            }
            var comparer = EqualityComparer<T>.Default;
            for (var index = 0; index < itemsA.Length; index++)
            {
                if (!comparer.Equals(itemsA[index], itemsB[index]))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Compares the current key with another object.
        /// </summary>
        /// <param name="obj">The other object.</param>
        /// <returns>True if the object is a <see cref="SequenceKey{T}"/> with the same items in the same order.</returns>
        public override bool Equals(object obj) =>
            obj is SequenceKey<T> other && Equals(other);

        /// <summary>
        /// Returns the hashcode of the key. It is only used to find the bucket; the equality is decided by <see cref="Equals(SequenceKey{T})"/>.
        /// </summary>
        /// <returns>The hashcode of the key.</returns>
        public override int GetHashCode() =>
            hashCode;

        #endregion

        #region Helpers

        /// <summary>
        /// Generates the hashcode of the items, in order.
        /// </summary>
        /// <param name="items">The list of items.</param>
        /// <returns>The generated hashcode.</returns>
        private static int GenerateHashCode(T[] items)
        {
            var result = items.Length;
            foreach (var item in items)
            {
                result = HashCode.Combine(result, item);
            }
            return result;
        }

        #endregion
    }
}
