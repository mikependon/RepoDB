#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RepoDb.Data.Helpers
{
    /// <summary>
    /// A forward-only <see cref="DbDataReader"/> over the rows of a file. The values are the text of the file (unless intercepted), or <see cref="DBNull"/> if missing.
    /// </summary>
    internal sealed class FileDataReader : DbDataReader
    {
        #region Private Variables

        private bool _closed;
        private readonly IList<string> _columns;
        private object[] _current;
        private bool _hasRows;
        private readonly IDictionary<string, int> _index;
        private object[] _next;
        private RowObserver _observer;
        private bool _peeked;
        private readonly IImportRowReader _reader;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new instance of <see cref="FileDataReader"/>.
        /// </summary>
        /// <param name="reader">The reader of the rows, which this instance disposes.</param>
        /// <param name="columns">The distinct names of the columns.</param>
        public FileDataReader(IImportRowReader reader,
            IList<string> columns)
        {
            _reader = reader;
            _columns = columns;
            _index = columns.Select((name, position) => new KeyValuePair<string, int>(name,
                    position))
                .ToDictionary(pair => pair.Key,
                    pair => pair.Value,
                    StringComparer.OrdinalIgnoreCase);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Sets the observer of the rows that are read.
        /// </summary>
        /// <param name="observer">The observer.</param>
        /// <returns>This reader.</returns>
        public FileDataReader Observe(RowObserver observer)
        {
            _observer = observer;
            return this;
        }

        /// <summary>
        /// Moves to the next row.
        /// </summary>
        /// <returns>Whether there is a row.</returns>
        public override bool Read()
        {
            EnsureOpen();
            if (!_peeked)
            {
                Buffer(_reader.Next(_index,
                    _columns.Count));
            }

            return Advance();
        }

        /// <summary>
        /// Moves to the next row in an asynchronous way.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the operation.</param>
        /// <returns>Whether there is a row.</returns>
        public override async Task<bool> ReadAsync(CancellationToken cancellationToken)
        {
            EnsureOpen();
            cancellationToken.ThrowIfCancellationRequested();
            if (!_peeked)
            {
                Buffer(await _reader.NextAsync(_index,
                    _columns.Count,
                    cancellationToken).ConfigureAwait(false));
            }

            return Advance();
        }

        /// <summary>
        /// Checks for another result, which a file does not have.
        /// </summary>
        /// <returns>Always <c>false</c>.</returns>
        public override bool NextResult()
        {
            return false;
        }

        /// <summary>
        /// Closes the file.
        /// </summary>
        public override void Close()
        {
            _closed = true;
            _current = null;
            _reader.Dispose();
        }

        /// <summary>
        /// Gets the name of a column.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The name.</returns>
        public override string GetName(int ordinal) =>
            _columns[ordinal];

        /// <summary>
        /// Gets the position of a column (the case is ignored).
        /// </summary>
        /// <param name="name">The name of the column.</param>
        /// <returns>The position.</returns>
        public override int GetOrdinal(string name)
        {
            return _index.TryGetValue(name,
                out var ordinal) ? ordinal : throw new IndexOutOfRangeException($"The column '{name}' does not exist on the file.");
        }

        /// <summary>
        /// Gets the type of the values of a column.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns><see cref="string"/>, or <see cref="object"/> if the rows are intercepted.</returns>
        public override Type GetFieldType(int ordinal) =>
            _observer?.Intercepts == true ? typeof(object) : typeof(string);

        /// <summary>
        /// Gets the name of the type of a column.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The name of the type.</returns>
        public override string GetDataTypeName(int ordinal) =>
            GetFieldType(ordinal).Name;

        /// <summary>
        /// Gets a value of the current row.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The text, or <see cref="DBNull"/>.</returns>
        public override object GetValue(int ordinal)
        {
            if (_current == null)
            {
                throw new InvalidOperationException("There is no current row.");
            }

            return _current[ordinal] ?? DBNull.Value;
        }

        /// <summary>
        /// Copies the values of the current row.
        /// </summary>
        /// <param name="values">The destination array.</param>
        /// <returns>The number of values copied.</returns>
        public override int GetValues(object[] values)
        {
            var count = Math.Min(values.Length,
                FieldCount);
            for (var i = 0; i < count; i++)
            {
                values[i] = GetValue(i);
            }

            return count;
        }

        /// <summary>
        /// Checks whether a value is missing.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>Whether it is <see cref="DBNull"/>.</returns>
        public override bool IsDBNull(int ordinal) =>
            GetValue(ordinal) == DBNull.Value;

        /// <summary>
        /// Gets a value converted to <c>bool</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override bool GetBoolean(int ordinal) =>
            Get<bool>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>byte</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override byte GetByte(int ordinal) =>
            Get<byte>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>char</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override char GetChar(int ordinal) =>
            Get<char>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>DateTime</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override DateTime GetDateTime(int ordinal) =>
            Get<DateTime>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>decimal</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override decimal GetDecimal(int ordinal) =>
            Get<decimal>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>double</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override double GetDouble(int ordinal) =>
            Get<double>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>float</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override float GetFloat(int ordinal) =>
            Get<float>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>Guid</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override Guid GetGuid(int ordinal) =>
            Get<Guid>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>short</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override short GetInt16(int ordinal) =>
            Get<short>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>int</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override int GetInt32(int ordinal) =>
            Get<int>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>long</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override long GetInt64(int ordinal) =>
            Get<long>(ordinal);

        /// <summary>
        /// Gets a value converted to <c>string</c> with the invariant culture.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The value.</returns>
        public override string GetString(int ordinal) =>
            Get<string>(ordinal);

        /// <summary>
        /// Copies a part of a value as bytes (from base 64).
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <param name="dataOffset">Where to start in the value.</param>
        /// <param name="buffer">The destination, or <c>null</c> to get the length.</param>
        /// <param name="bufferOffset">Where to start in the destination.</param>
        /// <param name="length">The maximum number to copy.</param>
        /// <returns>The number copied, or the length of the value.</returns>
        public override long GetBytes(int ordinal,
            long dataOffset,
            byte[] buffer,
            int bufferOffset,
            int length) =>
            Copy(Get<byte[]>(ordinal),
                dataOffset,
                buffer,
                bufferOffset,
                length);

        /// <summary>
        /// Copies a part of a value as chars.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <param name="dataOffset">Where to start in the value.</param>
        /// <param name="buffer">The destination, or <c>null</c> to get the length.</param>
        /// <param name="bufferOffset">Where to start in the destination.</param>
        /// <param name="length">The maximum number to copy.</param>
        /// <returns>The number copied, or the length of the value.</returns>
        public override long GetChars(int ordinal,
            long dataOffset,
            char[] buffer,
            int bufferOffset,
            int length) =>
            Copy(GetString(ordinal).ToCharArray(),
                dataOffset,
                buffer,
                bufferOffset,
                length);

        /// <summary>
        /// Gets the enumerator of the rows.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public override IEnumerator GetEnumerator() =>
            new DbEnumerator(this);

        #endregion

        #region Properties

        /// <summary>
        /// Gets the depth of nesting, which is always 0.
        /// </summary>
        public override int Depth => 0;

        /// <summary>
        /// Gets the number of columns.
        /// </summary>
        public override int FieldCount => _columns.Count;

        /// <summary>
        /// Gets whether the file has at least one row.
        /// </summary>
        public override bool HasRows
        {
            get
            {
                Peek();
                return _hasRows;
            }
        }

        /// <summary>
        /// Gets whether the reader is closed.
        /// </summary>
        public override bool IsClosed => _closed;

        /// <summary>
        /// Gets a value by the position of its column.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        public override object this[int ordinal] => GetValue(ordinal);

        /// <summary>
        /// Gets a value by the name of its column.
        /// </summary>
        /// <param name="name">The name of the column.</param>
        public override object this[string name] => GetValue(GetOrdinal(name));

        /// <summary>
        /// Gets the number of affected rows, which is always -1.
        /// </summary>
        public override int RecordsAffected => -1;

        #endregion

        #region Private Methods

        /// <summary>
        /// Makes the buffered row the current one.
        /// </summary>
        /// <returns>Whether there is a row.</returns>
        private bool Advance()
        {
            _current = _observer == null ? _next : _observer.Observe(_next,
                _columns);
            _next = null;
            _peeked = false;
            return _current != null;
        }

        /// <summary>
        /// Holds a row that was read ahead.
        /// </summary>
        /// <param name="values">The values of the row, or <c>null</c>.</param>
        private void Buffer(object[] values)
        {
            _next = values;
            _peeked = true;
            _hasRows |= values != null;
        }

        /// <summary>
        /// Copies a part of an array.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="dataOffset">Where to start in the source.</param>
        /// <param name="buffer">The destination, or <c>null</c>.</param>
        /// <param name="bufferOffset">Where to start in the destination.</param>
        /// <param name="length">The maximum number to copy.</param>
        /// <returns>The number copied, or the length of the source.</returns>
        private static long Copy<T>(T[] source,
            long dataOffset,
            T[] buffer,
            int bufferOffset,
            int length)
        {
            if (buffer == null)
            {
                return source.Length;
            }

            var count = (int)Math.Max(0,
                Math.Min(length,
                    source.Length - dataOffset));
            if (count > 0)
            {
                Array.Copy(source,
                    (int)dataOffset,
                    buffer,
                    bufferOffset,
                    count);
            }

            return count;
        }

        /// <summary>
        /// Throws if the reader is closed.
        /// </summary>
        private void EnsureOpen()
        {
            if (_closed)
            {
                throw new InvalidOperationException("The reader is closed.");
            }
        }

        /// <summary>
        /// Converts a value of the current row.
        /// </summary>
        /// <param name="ordinal">The position of the column.</param>
        /// <returns>The converted value.</returns>
        private T Get<T>(int ordinal)
        {
            var value = IsDBNull(ordinal) ? null : ValueConverter.Convert(GetValue(ordinal),
                typeof(T));
            return value == null ? throw new InvalidCastException($"The column '{GetName(ordinal)}' has no value.") : (T)value;
        }

        /// <summary>
        /// Reads ahead if no row was found yet.
        /// </summary>
        private void Peek()
        {
            if (!_hasRows && !_peeked && !_closed)
            {
                Buffer(_reader.Next(_index,
                    _columns.Count));
            }
        }

        #endregion
    }
}
