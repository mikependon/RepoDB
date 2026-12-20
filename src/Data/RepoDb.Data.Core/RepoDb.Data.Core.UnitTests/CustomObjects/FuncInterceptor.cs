#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using RepoDb.Data.Interfaces;
using RepoDb.Data.Models;

namespace RepoDb.Data.Core.UnitTests.CustomObjects
{
    /// <summary>
    /// An interceptor that runs a function over a row.
    /// </summary>
    public sealed class FuncInterceptor : IDataInterceptor<Row>
    {
        #region Private Variables

        private readonly Func<Row, Row> _transform;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="FuncInterceptor"/>.
        /// </summary>
        /// <param name="transform">The function.</param>
        public FuncInterceptor(Func<Row, Row> transform)
        {
            _transform = transform;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Runs the function.
        /// </summary>
        /// <param name="data">The row.</param>
        /// <returns>The result.</returns>
        public Row Transform(Row data) =>
            _transform(data);

        #endregion
    }
}
