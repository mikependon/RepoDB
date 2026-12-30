#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Data;
using System.Linq;

namespace RepoDb.Requests
{
    /// <summary>
    /// A base class for all operational request.
    /// </summary>
    internal abstract class BaseRequest(string name,
        IDbConnection connection,
        IDbTransaction transaction,
        IStatementBuilder statementBuilder = null) : IEquatable<BaseRequest>
    {

        /// <summary>
        /// Gets the type.
        /// </summary>
        [DynamicallyAccessedMembers(Trimming.Entity)]
        public Type Type { get; internal set; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name { get; } = name;

        /// <summary>
        /// Gets the connection object.
        /// </summary>
        public IDbConnection Connection { get; } = connection;

        /// <summary>
        /// Gets the transaction object.
        /// </summary>
        public IDbTransaction Transaction { get; } = transaction;

        /// <summary>
        /// Gets the statement builder.
        /// </summary>
        public IStatementBuilder StatementBuilder { get; } = statementBuilder;

        #region Equality and comparers

        private int? hashCode = null;

        /// <summary>
        /// Returns the hashcode for this <see cref="BaseRequest"/>.
        /// </summary>
        /// <returns>The hashcode value.</returns>
        public override int GetHashCode()
        {
            // Make sure to return if it is already provided
            if (this.hashCode != null)
            {
                return this.hashCode.Value;
            }

            // Set and return the hashcode
            return (this.hashCode = HashCode.Combine(GetType(), Connection?.GetType(), StatementBuilder?.GetType())).Value;
        }

        /// <summary>
        /// Compares the <see cref="BaseRequest"/> object equality against the given target object.
        /// </summary>
        /// <param name="obj">The object to be compared to the current object.</param>
        /// <returns>True if the instances are equals.</returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as BaseRequest);
        }

        /// <summary>
        /// Compares the <see cref="BaseRequest"/> object equality against the given target object. Two requests are equal if
        /// they are of the same operation, for the same object, for the same type of connection and statement builder, and with
        /// the same arguments. The hashcode is only used as a shortcut.
        /// </summary>
        /// <param name="other">The object to be compared to the current object.</param>
        /// <returns>True if the instances are equal.</returns>
        public bool Equals(BaseRequest other)
        {
            if (other is null)
            {
                return false;
            }
            if (ReferenceEquals(this, other))
            {
                return true;
            }
            return GetType() == other.GetType() &&
                GetHashCode() == other.GetHashCode() &&
                string.Equals(Name, other.Name, StringComparison.Ordinal) &&
                Connection?.GetType() == other.Connection?.GetType() &&
                StatementBuilder?.GetType() == other.StatementBuilder?.GetType() &&
                EqualsArguments(other);
        }

        /// <summary>
        /// Compares the arguments of the operation against the ones of the given request, which is of the same type.
        /// </summary>
        /// <param name="other">The request to be compared to the current request.</param>
        /// <returns>True if the arguments are equal.</returns>
        protected virtual bool EqualsArguments(BaseRequest other)
        {
            return true;
        }

        /// <summary>
        /// Compares two lists of items, in order.
        /// </summary>
        /// <typeparam name="T">The type of the items.</typeparam>
        /// <param name="itemsA">The first list.</param>
        /// <param name="itemsB">The second list.</param>
        /// <returns>True if both lists are null, or if they have the same items in the same order.</returns>
        protected static bool SequenceEquals<T>(IEnumerable<T> itemsA,
            IEnumerable<T> itemsB)
        {
            if (itemsA is null || itemsB is null)
            {
                return itemsA is null && itemsB is null;
            }
            return itemsA.SequenceEqual(itemsB);
        }

        /// <summary>
        /// Compares the equality of the two <see cref="BaseRequest"/> objects.
        /// </summary>
        /// <param name="objA">The first <see cref="BaseRequest"/> object.</param>
        /// <param name="objB">The second <see cref="BaseRequest"/> object.</param>
        /// <returns>True if the instances are equal.</returns>
        public static bool operator ==(BaseRequest objA,
            BaseRequest objB) =>
            (objA is null) ? objB is null : objA.Equals(objB);

        /// <summary>
        /// Compares the inequality of the two <see cref="BaseRequest"/> objects.
        /// </summary>
        /// <param name="objA">The first <see cref="BaseRequest"/> object.</param>
        /// <param name="objB">The second <see cref="BaseRequest"/> object.</param>
        /// <returns>True if the instances are not equal.</returns>
        public static bool operator !=(BaseRequest objA,
            BaseRequest objB) => !(objA == objB);

        #endregion
    }
}
