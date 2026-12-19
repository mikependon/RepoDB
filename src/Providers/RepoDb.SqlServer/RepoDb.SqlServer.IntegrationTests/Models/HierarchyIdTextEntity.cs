#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Attributes;
using RepoDb.PropertyHandlers.SqlServer;

namespace RepoDb.SqlServer.IntegrationTests.Models
{
    /// <summary>
    /// A row of the <c>hierarchyid</c> sample table whose key is held as its path text.
    /// </summary>
    [Map("[dbo].[HierarchyIdSample]")]
    public class HierarchyIdTextEntity
    {
        /// <summary>
        /// Gets or sets the path of the node.
        /// </summary>
        [PropertyHandler(typeof(SqlServerHierarchyIdToStringPropertyHandler))]
        public string Node { get; set; }

        /// <summary>
        /// Gets or sets the name of the node.
        /// </summary>
        public string Name { get; set; }
    }
}
