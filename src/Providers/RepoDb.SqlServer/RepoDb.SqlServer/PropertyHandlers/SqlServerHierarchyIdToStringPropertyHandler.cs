#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Interfaces;
using RepoDb.Options;
using System.Data.SqlTypes;

namespace RepoDb.PropertyHandlers.SqlServer
{
    /// <summary>
    /// A property handler that maps the SQL Server <c>hierarchyid</c> type into a <see cref="string"/> property.
    /// </summary>
    public class SqlServerHierarchyIdToStringPropertyHandler : IPropertyHandler<object, string>
    {
        #region Public Methods

        /// <summary>
        /// Converts the <c>hierarchyid</c> value, as returned by the database, into its path text.
        /// </summary>
        /// <param name="input">The <c>hierarchyid</c> value of the column, as returned by the driver.</param>
        /// <param name="options">The options of the property handler for reading the value.</param>
        /// <returns>
        /// The path text (i.e.: <c>/1/1/</c>), or <c>null</c> when the value is <c>null</c>.
        /// </returns>
        public string Get(object input,
            PropertyHandlerGetOptions options) =>
            input is null or System.DBNull or INullable { IsNull: true } ? null : input.ToString();

        /// <summary>
        /// Passes the path text as is, which SQL Server converts implicitly into a <c>hierarchyid</c>.
        /// </summary>
        /// <param name="input">The path text to write.</param>
        /// <param name="options">The options of the property handler for writing the value.</param>
        /// <returns>
        /// The path text, or <c>null</c> when the path is <c>null</c>.
        /// </returns>
        public object Set(string input,
            PropertyHandlerSetOptions options) =>
            input;

        #endregion
    }
}
