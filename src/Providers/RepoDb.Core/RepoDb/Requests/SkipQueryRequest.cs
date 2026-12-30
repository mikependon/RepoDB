#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Extensions;
using RepoDb.Interfaces;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Data;

namespace RepoDb.Requests
{
    /// <summary>
    /// A class that holds the value of the 'BatchQuery' operation arguments.
    /// </summary>
    /// <remarks>
    /// Creates a new instance of <see cref="BatchQueryRequest"/> object.
    /// </remarks>
    /// <param name="name">The name of the request.</param>
    /// <param name="connection">The connection object.</param>
    /// <param name="transaction">The transaction object.</param>
    /// <param name="fields">The list of the target fields.</param>
    /// <param name="skip">The number of rows to skip.</param>
    /// <param name="take">The number of rows per batch.</param>
    /// <param name="orderBy">The list of order fields.</param>
    /// <param name="where">The query expression.</param>
    /// <param name="hints">The hints for the table.</param>
    /// <param name="statementBuilder">The statement builder.</param>
    internal class SkipQueryRequest(string name,
        IDbConnection connection,
        IDbTransaction transaction,
        IEnumerable<Field> fields,
        int skip,
        int take,
        IEnumerable<OrderField> orderBy,
        QueryGroup where = null,
        string hints = null,
        IStatementBuilder statementBuilder = null) : BaseRequest(name,
              connection,
              transaction,
              statementBuilder)
    {
        private int? hashCode = null;

        /// <summary>
        /// Creates a new instance of <see cref="BatchQueryRequest"/> object.
        /// </summary>
        /// <param name="type">The target type.</param>
        /// <param name="connection">The connection object.</param>
        /// <param name="transaction">The transaction object.</param>
        /// <param name="fields">The list of the target fields.</param>
        /// <param name="skip">The number of rows to skip.</param>
        /// <param name="take">The number of rows per batch.</param>
        /// <param name="orderBy">The list of order fields.</param>
        /// <param name="where">The query expression.</param>
        /// <param name="hints">The hints for the table.</param>
        /// <param name="statementBuilder">The statement builder.</param>
        public SkipQueryRequest([DynamicallyAccessedMembers(Trimming.Entity)] Type type,
            IDbConnection connection,
            IDbTransaction transaction,
            IEnumerable<Field> fields,
            int skip,
            int take,
            IEnumerable<OrderField> orderBy,
            QueryGroup where = null,
            string hints = null,
            IStatementBuilder statementBuilder = null)
            : this(ClassMappedNameCache.Get(type),
                  connection,
                  transaction,
                  fields,
                  skip,
                  take,
                  orderBy,
                  where,
                  hints,
                  statementBuilder)
        {
            Type = type;
        }

        /// <summary>
        /// Gets the target fields.
        /// </summary>
        public IEnumerable<Field> Fields { get; set; } = fields?.AsList();

        /// <summary>
        /// Gets the query expression used.
        /// </summary>
        public QueryGroup Where { get; } = where;

        /// <summary>
        /// Gets the number of rows to skip.
        /// </summary>
        public int Skip { get; } = skip;

        /// <summary>
        /// Gets the number of rows per batch.
        /// </summary>
        public int RowsPerBatch { get; } = take;

        /// <summary>
        /// Gets the list of the order fields.
        /// </summary>
        public IEnumerable<OrderField> OrderBy { get; } = orderBy?.AsList();

        /// <summary>
        /// Gets the hints for the table.
        /// </summary>
        public string Hints { get; } = hints;

        #region Equality and comparers

        /// <summary>
        /// Returns the hashcode for this <see cref="BatchQueryRequest"/>.
        /// </summary>
        /// <returns>The hashcode value.</returns>
        public override int GetHashCode()
        {
            // Make sure to return if it is already provided
            if (this.hashCode != null)
            {
                return this.hashCode.Value;
            }

            // Get first the entity hash code
            var computedHashCode = HashCode.Combine(base.GetHashCode(), Name, ".BatchQuery");

            // Add the fields
            if (Fields != null)
            {
                foreach (var field in Fields)
                {
                    computedHashCode = HashCode.Combine(computedHashCode, field);
                }
            }

            // Add the expression
            if (Where != null)
            {
                computedHashCode = HashCode.Combine(computedHashCode, Where);
            }

            // Add the order fields
            if (OrderBy != null)
            {
                foreach (var orderField in OrderBy)
                {
                    computedHashCode = HashCode.Combine(computedHashCode, orderField);
                }
            }

            // Add the page
            computedHashCode = HashCode.Combine(computedHashCode, Skip);

            // Add the rows per batch
            computedHashCode = HashCode.Combine(computedHashCode, RowsPerBatch);

            // Add the hints
            if (!string.IsNullOrWhiteSpace(Hints))
            {
                computedHashCode = HashCode.Combine(computedHashCode, Hints);
            }

            // Set and return the hashcode
            return (this.hashCode = computedHashCode).Value;
        }

        /// <summary>
        /// Compares the arguments of the operation against the ones of the given <see cref="SkipQueryRequest"/> object.
        /// </summary>
        /// <param name="other">The request to be compared to the current request.</param>
        /// <returns>True if the arguments are equal.</returns>
        protected override bool EqualsArguments(BaseRequest other)
        {
            var request = (SkipQueryRequest)other;
            return SequenceEquals(Fields, request.Fields) &&
                Equals(Where, request.Where) &&
                SequenceEquals(OrderBy, request.OrderBy) &&
                Skip == request.Skip &&
                RowsPerBatch == request.RowsPerBatch &&
                string.Equals(Hints, request.Hints, StringComparison.Ordinal);
        }

        #endregion
    }
}
