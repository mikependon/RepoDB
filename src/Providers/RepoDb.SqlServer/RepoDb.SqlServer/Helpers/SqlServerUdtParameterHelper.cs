#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlTypes;

namespace RepoDb.Helpers
{
    /// <summary>
    /// A helper that configures a <see cref="SqlParameter"/> holding a value of a SQL Server CLR user-defined type.
    /// The types are matched by name, so that no dependency on the <c>Microsoft.SqlServer.Types</c> package is needed.
    /// </summary>
    internal static class SqlServerUdtParameterHelper
    {
        #region Private Methods

        /// <summary>
        /// Gets the SQL Server user-defined type name of the value.
        /// </summary>
        /// <param name="value">The value of the parameter.</param>
        /// <returns>
        /// The user-defined type name, or <c>null</c> when the value is not of a supported type.
        /// </returns>
        private static string GetUdtTypeName(object value) =>
            value?.GetType().FullName switch
            {
                "Microsoft.SqlServer.Types.SqlHierarchyId" => "hierarchyid",
                "Microsoft.SqlServer.Types.SqlGeography" => "geography",
                "Microsoft.SqlServer.Types.SqlGeometry" => "geometry",
                _ => null
            };

        /// <summary>
        /// Replaces a null user-defined type value with <see cref="DBNull.Value"/>.
        /// </summary>
        /// <param name="parameter">The parameter to update.</param>
        private static void SetDbNullWhenNull(SqlParameter parameter)
        {
            if (parameter.Value is INullable { IsNull: true })
            {
                parameter.Value = DBNull.Value;
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Sets the parameter as a user-defined type parameter when its value is of a supported type.
        /// </summary>
        /// <param name="parameter">The parameter to configure.</param>
        public static void Configure(SqlParameter parameter)
        {
            var udtTypeName = GetUdtTypeName(parameter?.Value);
            if (udtTypeName == null)
            {
                return;
            }

            parameter.SqlDbType = SqlDbType.Udt;
            parameter.UdtTypeName = udtTypeName;
            SetDbNullWhenNull(parameter);
        }

        #endregion
    }
}
