#region Copyright Attributions

// Copyright (c) 2020 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Attributes;
using RepoDb.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RepoDb.IntegrationTests.Operations
{
    /// <summary>
    /// An entity mapped to the identity table, used as the target type of the <c>tableNameX</c> overloads.
    /// </summary>
    [Map("[sc].[IdentityTable]")]
    public class QueryMultipleTableNameRow
    {
        public long Id { get; set; }
        public Guid RowGuid { get; set; }
        public bool? ColumnBit { get; set; }
        public DateTime? ColumnDateTime { get; set; }
        public DateTime? ColumnDateTime2 { get; set; }
        public decimal? ColumnDecimal { get; set; }
        public double? ColumnFloat { get; set; }
        public int? ColumnInt { get; set; }
        public string ColumnNVarChar { get; set; }
    }

    /// <summary>
    /// A trace that records the keys of the executed commands.
    /// </summary>
    public class QueryMultipleTableNameTrace : ITrace
    {
        public List<string> Keys { get; } = new List<string>();

        public void BeforeExecution(CancellableTraceLog log) => Keys.Add(log.Key);

        public void AfterExecution<TResult>(ResultTraceLog<TResult> log)
        {
        }

        public Task BeforeExecutionAsync(CancellableTraceLog log, CancellationToken cancellationToken = default)
        {
            BeforeExecution(log);
            return Task.CompletedTask;
        }

        public Task AfterExecutionAsync<TResult>(ResultTraceLog<TResult> log, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    internal static class QueryMultipleTableNameSupport
    {
        public const string TableName = "[sc].[IdentityTable]";

        public static readonly Field[] AllFields = Field.From("Id", "RowGuid", "ColumnBit", "ColumnDateTime", "ColumnDateTime2", "ColumnDecimal", "ColumnFloat", "ColumnInt", "ColumnNVarChar").ToArray();

        public static int? First(IEnumerable<QueryMultipleTableNameRow> rows) => rows.First().ColumnInt;

        public static int? DynamicFirst(IEnumerable<dynamic> rows) => (int?)rows.First().ColumnInt;

        public static string Ints(IEnumerable<QueryMultipleTableNameRow> rows) => string.Join(",", rows.Select(row => row.ColumnInt));

        public static string DynamicInts(IEnumerable<dynamic> rows) => string.Join(",", rows.Select(row => (int?)row.ColumnInt));

        public static bool HasNVarChar(QueryMultipleTableNameRow row) => row.ColumnNVarChar != null;

        public static bool DynamicHasNVarChar(dynamic row) => ((IDictionary<string, object>)row).ContainsKey("ColumnNVarChar");
    }
}
