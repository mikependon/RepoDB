#region Copyright Attributions

// Copyright (c) 2026 mamoreau-devolutions and Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

namespace RepoDb.DbSettings
{
    /// <summary>
    /// A setting class used for the Turso SQLite-compatible data provider.
    /// </summary>
    public sealed class TursoDbSetting : BaseDbSetting
    {
        /// <summary>
        /// Creates a new instance of <see cref="TursoDbSetting"/> class.
        /// </summary>
        public TursoDbSetting()
            : this(true)
        { }

        /// <summary>
        /// Creates a new instance of <see cref="TursoDbSetting"/> class.
        /// </summary>
        public TursoDbSetting(bool isExecuteReaderDisposable)
        {
            AreIndexNamesUniquePerSchema = true;
            AreTableHintsSupported = false;
            ClosingQuote = "]";
            DefaultSchema = null;
            IsAffectedRowsSupported = true;
            IsDirectionSupported = false;
            IsExecuteReaderDisposable = isExecuteReaderDisposable;
            IsMultiStatementExecutable = true;
            IsInsertAllBatchable = true;
            IsPreparable = true;
            IsSchemaSupported = false;
            IsTransactionSupported = true;
            IsExplicitIdentitySupported = true;
            IsUseUpsert = true;
            RequiresDbTypeBeforeValue = false;
            SkipsUnreferencedParameters = false;
            MaxParameterCount = 999;
            MultiStatementSeparator = ";";
            OpeningQuote = "[";
            ParameterPrefix = "@";
            Provider = "TURSO";
            SqlTextParameterPrefix = "@";
        }
    }
}
