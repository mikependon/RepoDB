#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System;
using RepoDb.Data.Helpers;

namespace RepoDb.Data
{
    /// <summary>
    /// Converts the text of a file into the type of a column, with the same rules as the <c>ImportDataFrom*</c> operations.
    /// </summary>
    public static class DataValueConverter
    {
        #region Public Methods

        /// <summary>
        /// Converts a value with the invariant culture. An empty text is <c>null</c> for a type that is not a text or a binary.
        /// </summary>
        /// <param name="value">The value. <c>null</c> and <see cref="DBNull"/> give <c>null</c>.</param>
        /// <param name="type">The type to convert to, or <c>null</c> to keep the value as it is.</param>
        /// <returns>The converted value, or <c>null</c>.</returns>
        /// <exception cref="FormatException">The value cannot be converted into the type.</exception>
        public static object Convert(object value,
            Type type) =>
            ValueConverter.Convert(value is DBNull ? null : value,
                type);

        #endregion
    }
}
