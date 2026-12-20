#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using RepoDb.Data.Interfaces;
using RepoDb.Data.Models;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// Runs the interceptors over the rows that are read, and reports the progress.
    /// </summary>
    internal sealed class RowObserver
    {
        #region Private Variables

        private List<Column> _columns;
        private bool _completed;
        private readonly IList<IDataInterceptor<Row>> _interceptors;
        private readonly ReadProgress _progress = new ReadProgress { Start = DateTime.UtcNow };
        private readonly Action<ReadProgress> _progressCallback;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="RowObserver"/>.
        /// </summary>
        /// <param name="interceptors">The interceptors of the rows, or <c>null</c>.</param>
        /// <param name="progressCallback">The callback of the progress, or <c>null</c>.</param>
        public RowObserver(IList<IDataInterceptor<Row>> interceptors,
            Action<ReadProgress> progressCallback)
        {
            _interceptors = RowInterception.Normalize(interceptors);
            _progressCallback = progressCallback;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Observes the next row, or the end of the rows.
        /// </summary>
        /// <param name="values">The values of the row, or <c>null</c> at the end.</param>
        /// <param name="names">The names of the columns.</param>
        /// <returns>The values after the interceptors, or <c>null</c> at the end.</returns>
        public object[] Observe(object[] values,
            IList<string> names)
        {
            if (values == null)
            {
                Complete();
                return null;
            }

            var result = Intercept(values,
                names);
            Count();
            return result;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets whether there are interceptors.
        /// </summary>
        public bool Intercepts => _interceptors != null;

        /// <summary>
        /// Gets the number of rows between two reports of the progress.
        /// </summary>
        public static int ProgressInterval => 10000;

        #endregion

        #region Private Methods

        /// <summary>
        /// Reports the end of the rows once.
        /// </summary>
        private void Complete()
        {
            if (_completed)
            {
                return;
            }

            _completed = true;
            _progressCallback?.Invoke(_progress);
        }

        /// <summary>
        /// Counts a row and reports the progress at every interval.
        /// </summary>
        private void Count()
        {
            _progress.RowCount++;
            if (_progress.RowCount % ProgressInterval == 0)
            {
                _progressCallback?.Invoke(_progress);
            }
        }

        /// <summary>
        /// Runs the interceptors over a row.
        /// </summary>
        /// <param name="values">The values of the row.</param>
        /// <param name="names">The names of the columns.</param>
        /// <returns>The values.</returns>
        private object[] Intercept(object[] values,
            IList<string> names)
        {
            if (_interceptors == null)
            {
                return values;
            }

            var row = RowInterception.Apply(new Row(GetColumns(names),
                    values),
                _interceptors);
            ThrowIfReshaped(row,
                names);
            return row.Values.ToArray();
        }

        /// <summary>
        /// Gets the columns of the rows.
        /// </summary>
        /// <param name="names">The names of the columns.</param>
        /// <returns>The columns.</returns>
        private List<Column> GetColumns(IList<string> names) =>
            _columns ?? (_columns = names.Select(name => new Column(name,
                    typeof(string)))
                .ToList());

        /// <summary>
        /// Throws if the interceptors added, removed or reordered columns.
        /// </summary>
        /// <param name="row">The intercepted row.</param>
        /// <param name="names">The names of the columns.</param>
        private static void ThrowIfReshaped(Row row,
            IList<string> names)
        {
            if (!row.Columns
                    .Select(column => column.Name)
                    .SequenceEqual(names,
                        StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("The data interceptors must not add, remove or reorder the columns.");
            }
        }

        #endregion
    }
}
