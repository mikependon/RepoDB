#region Copyright Attributions

// Copyright (c) 2026 Michael Camara Pendon.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Attributes;

namespace RepoDb.AuroraDb.MySqlConnector.BulkOperations.IntegrationTests.Models
{
    /// <summary>
    /// A row of the tables that miss a key.
    /// </summary>
    public class KeylessItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Map("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [Map("name")]
        public string Name { get; set; }

        #endregion
    }
}
