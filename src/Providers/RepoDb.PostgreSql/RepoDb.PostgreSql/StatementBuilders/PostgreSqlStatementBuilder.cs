#region Copyright Attributions

// Copyright (c) 2019 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using Npgsql;
using RepoDb.Exceptions;
using RepoDb.Extensions;
using RepoDb.Interfaces;
using RepoDb.Resolvers;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace RepoDb.StatementBuilders
{
    /// <summary>
    /// A class used to build a SQL Statement for PostgreSql.
    /// </summary>
    public sealed class PostgreSqlStatementBuilder : BaseStatementBuilder
    {
        /// <summary>
        /// Creates a new instance of <see cref="PostgreSqlStatementBuilder"/> object.
        /// </summary>
        public PostgreSqlStatementBuilder()
            : this(DbSettingMapper.Get<NpgsqlConnection>(),
                  new PostgreSqlConvertFieldResolver(),
                  new ClientTypeToAverageableClientTypeResolver())
        { }

        /// <summary>
        /// Creates a new instance of <see cref="PostgreSqlStatementBuilder"/> class.
        /// </summary>
        /// <param name="dbSetting">The database settings object currently in used.</param>
        /// <param name="convertFieldResolver">The resolver used when converting a field in the database layer.</param>
        /// <param name="averageableClientTypeResolver">The resolver used to identity the type for average.</param>
        public PostgreSqlStatementBuilder(IDbSetting dbSetting,
            IResolver<Field, IDbSetting, string> convertFieldResolver = null,
            IResolver<Type, Type> averageableClientTypeResolver = null)
            : base(dbSetting,
                  convertFieldResolver,
                  averageableClientTypeResolver)
        { }

        #region CreateBatchQuery

        /// <summary>
        /// Creates a SQL Statement for batch query operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields to be queried.</param>
        /// <param name="page">The page of the batch.</param>
        /// <param name="rowsPerBatch">The number of rows per batch.</param>
        /// <param name="orderBy">The list of fields for ordering.</param>
        /// <param name="where">The query expression.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for batch query operation.</returns>
        public override string CreateBatchQuery(string tableName,
            IEnumerable<Field> fields,
            int page,
            int rowsPerBatch,
            IEnumerable<OrderField> orderBy = null,
            QueryGroup where = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);

            // Validate the hints
            GuardHints(hints);

            // There should be fields
            if (fields?.Any() != true)
            {
                throw new EmptyException($"The list of queryable fields must not be null for '{tableName}'.");
            }

            // Validate order by
            if (orderBy == null || orderBy.Any() != true)
            {
                throw new EmptyException("The argument 'orderBy' is required.");
            }

            // Validate the page
            if (page < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "The page must be equals or greater than 0.");
            }

            // Validate the page
            if (rowsPerBatch < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(rowsPerBatch), "The rows per batch must be equals or greater than 1.");
            }

            // Skipping variables
            var skip = (page * rowsPerBatch);

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear()
                .Select()
                .FieldsFrom(fields, DbSetting)
                .From()
                .TableNameFrom(tableName, DbSetting)
                .WhereFrom(where, DbSetting)
                .OrderByFrom(orderBy, DbSetting)
                .LimitOffset(rowsPerBatch, skip)
                .End();

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region CreateExists

        /// <summary>
        /// Creates a SQL Statement for exists operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="where">The query expression.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for exists operation.</returns>
        public override string CreateExists(string tableName,
            QueryGroup where = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);

            // Validate the hints
            GuardHints(hints);

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear()
                .Select()
                .WriteText("1 AS \"ExistsValue\"")
                .From()
                .TableNameFrom(tableName, DbSetting)
                .HintsFrom(hints)
                .WhereFrom(where, DbSetting)
                .Limit(1)
                .End();

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region CreateInsert

        /// <summary>
        /// Creates a SQL Statement for insert operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields to be inserted.</param>
        /// <param name="primaryField">The primary field from the database.</param>
        /// <param name="identityField">The identity field from the database.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for insert operation.</returns>
        public override string CreateInsert(string tableName,
            IEnumerable<Field> fields = null,
            DbField primaryField = null,
            DbField identityField = null,
            string hints = null)
        {
            // Initialize the builder
            var builder = new QueryBuilder();

            // Call the base
            builder.WriteText(
                base.CreateInsert(tableName,
                    fields,
                    primaryField,
                    identityField,
                    hints));

            // Variables needed
            var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);
            var returnValue = "NULL";

            // Set the return value
            if (keyColumn != null)
            {
                var databaseType = GetDatabaseType(keyColumn);
                returnValue = string.IsNullOrWhiteSpace(databaseType) ?
                    keyColumn.Name.AsQuoted(DbSetting) : $"CAST({keyColumn.Name.AsQuoted(DbSetting)} AS {databaseType})";
            }

            // Get the string
            var sql = builder.GetString().Trim();

            // Append the result
            sql = string.Concat(sql.Substring(0, sql.Length - 1),
                "RETURNING ", returnValue, " AS ", "Result".AsQuoted(DbSetting), " ;");

            // Return the query
            return sql;
        }

        #endregion

        #region CreateInsertAll

        /// <summary>
        /// Creates a SQL Statement for insert-all operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields to be inserted.</param>
        /// <param name="batchSize">The batch size of the operation.</param>
        /// <param name="primaryField">The primary field from the database.</param>
        /// <param name="identityField">The identity field from the database.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for insert operation.</returns>
        public override string CreateInsertAll(string tableName,
            IEnumerable<Field> fields = null,
            int batchSize = Constant.DefaultBatchOperationSize,
            DbField primaryField = null,
            DbField identityField = null,
            string hints = null)
        {
            #region Old

            // PGSQL is failing if we are using sub-table expression.
            // See: https://github.com/mikependon/RepoDB/issues/1143

            //// Call the base
            //var commandText = base.CreateInsertAll(tableName,
            //    fields,
            //    batchSize,
            //    primaryField,
            //    identityField,
            //    hints);

            //// Variables needed
            //var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);

            //// Set the return value
            //if (keyColumn != null)
            //{
            //    var dbType = new ClientTypeToDbTypeResolver().Resolve(keyColumn.Type);
            //    var databaseType = (dbType != null) ? new DbTypeToPostgreSqlStringNameResolver().Resolve(dbType.Value) : null;
            //    var returnValue = keyColumn == null ? "NULL" :
            //        string.IsNullOrWhiteSpace(databaseType) ?
            //            keyColumn.Name.AsQuoted(DbSetting) :
            //                string.Concat("CAST(", keyColumn.Name.AsQuoted(DbSetting), " AS ", databaseType, ")");
            //    var result = string.Concat("RETURNING ", returnValue, $" AS ", "Result".AsQuoted(DbSetting), " ");
            //    commandText = commandText.Insert(commandText.Length - 1, result);
            //}

            //// Return the query
            //return commandText;

            #endregion

            // Ensure with guards
            GuardTableName(tableName);
            GuardHints(hints);
            GuardPrimary(primaryField);
            GuardIdentity(identityField);

            // Validate the multiple statement execution
            ValidateMultipleStatementExecution(batchSize);

            // Verify the fields
            if (fields?.Any() != true)
            {
                throw new EmptyException("The list of fields cannot be null or empty.");
            }

            // Primary Key
            if (primaryField != null &&
                primaryField.HasDefaultValue == false &&
                !string.Equals(primaryField.Name, identityField?.Name, StringComparison.OrdinalIgnoreCase))
            {
                var isPresent = fields
                    .FirstOrDefault(f =>
                        string.Equals(f.Name, primaryField.Name, StringComparison.OrdinalIgnoreCase)) != null;

                if (isPresent == false)
                {
                    throw new PrimaryFieldNotFoundException($"As the primary field '{primaryField.Name}' is not an identity nor has a default value, it must be present on the insert operation.");
                }
            }

            // Insertable fields
            var insertableFields = fields
                .Where(f =>
                    !string.Equals(f.Name, identityField?.Name, StringComparison.OrdinalIgnoreCase));

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear();

            // Compose
            builder
                .Insert()
                .Into()
                .TableNameFrom(tableName, DbSetting)
                .HintsFrom(hints)
                .OpenParen()
                .FieldsFrom(insertableFields, DbSetting)
                .CloseParen()
                .Values();

            // Iterate the indexes
            for (var index = 0; index < batchSize; index++)
            {
                builder
                    .OpenParen()
                    .ParametersFrom(insertableFields, index, DbSetting)
                    .CloseParen();

                if (index < batchSize - 1)
                {
                    builder
                        .WriteText(",");
                }
            }

            // Variables needed
            var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);

            // Set the return value
            if (keyColumn != null)
            {
                var dbType = new ClientTypeToDbTypeResolver().Resolve(keyColumn.Type);
                var databaseType = (dbType != null) ? new DbTypeToPostgreSqlStringNameResolver().Resolve(dbType.Value) : null;
                var returnValue = keyColumn == null ? "NULL" :
                    string.IsNullOrWhiteSpace(databaseType) ?
                        keyColumn.Name.AsQuoted(DbSetting) :
                            string.Concat("CAST(", keyColumn.Name.AsQuoted(DbSetting), " AS ", databaseType, ")");
                builder
                    .WriteText(
                        string.Concat("RETURNING ", returnValue, $" AS ", "Result".AsQuoted(DbSetting)));
            }

            // Return the query
            return builder
                .End()
                .GetString();
        }

        #endregion

        #region CreateMerge

        /// <summary>
        /// Creates a SQL Statement for merge operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields to be merged.</param>
        /// <param name="qualifiers">The list of the qualifier <see cref="Field"/> objects.</param>
        /// <param name="primaryField">The primary field from the database.</param>
        /// <param name="identityField">The identity field from the database.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for merge operation.</returns>
        public override string CreateMerge(string tableName,
            IEnumerable<Field> fields,
            IEnumerable<Field> qualifiers = null,
            DbField primaryField = null,
            DbField identityField = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);
            GuardHints(hints);
            GuardPrimary(primaryField);
            GuardIdentity(identityField);

            // Verify the fields
            if (fields?.Any() != true)
            {
                throw new EmptyException($"The list of fields cannot be null or empty.");
            }

            // Set the qualifiers
            if (qualifiers?.Any() != true && primaryField != null)
            {
                qualifiers = primaryField.AsField().AsEnumerable();
            }

            // Validate the qualifiers
            if (qualifiers?.Any() != true)
            {
                if (primaryField == null)
                {
                    throw new PrimaryFieldNotFoundException($"The is no primary field from the table '{tableName}' that can be used as qualifier.");
                }
                else
                {
                    throw new InvalidQualifiersException($"There are no defined qualifier fields.");
                }
            }

            // Initialize the builder
            var builder = new QueryBuilder();

            // Remove the qualifiers from the fields
            var updatableFields = fields
                .Where(f =>
                    qualifiers?.Any(qf => string.Equals(qf.Name, f.Name, StringComparison.OrdinalIgnoreCase)) != true)
                .AsList();

            if (IsIdentityQualified(fields, qualifiers, identityField))
            {
                return BuildIdentityQualifiedMerge(tableName, fields, qualifiers, updatableFields, primaryField, identityField, 0, null);
            }

            // Build the query
            builder.Clear()
                .Insert()
                .Into()
                .TableNameFrom(tableName, DbSetting)
                .OpenParen()
                .FieldsFrom(fields, DbSetting)
                .CloseParen();

            // Override the system value
            if (identityField != null)
            {
                builder.WriteText("OVERRIDING SYSTEM VALUE");
            }

            // Continue
            builder
                .Values()
                .OpenParen()
                .ParametersFrom(fields, 0, DbSetting)
                .CloseParen()
                .OnConflict(qualifiers, DbSetting)
                .DoUpdate()
                .Set()
                .FieldsAndParametersFrom(updatableFields, 0, DbSetting);

            // Variables needed
            var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);
            var returnValue = "NULL";

            // Key Column
            if (keyColumn != null)
            {
                var databaseType = GetDatabaseType(keyColumn);
                returnValue = string.IsNullOrWhiteSpace(databaseType) ?
                    keyColumn.Name.AsQuoted(DbSetting) : $"CAST({keyColumn.Name.AsQuoted(DbSetting)} AS {databaseType})";
            }

            // Get the string
            var sql = string.Concat("RETURNING ", returnValue, " AS ", "Result".AsQuoted(DbSetting));

            // Set the result
            builder
                .WriteText(sql);

            // End the builder
            builder.End();

            // Return the query
            return builder.GetString();
        }

        /// <summary>
        /// Gets a value that indicates whether the identity field is one of the qualifiers.
        /// </summary>
        private static bool IsIdentityQualified(IEnumerable<Field> fields,
            IEnumerable<Field> qualifiers,
            DbField identityField) =>
            identityField != null &&
            qualifiers.Any(qf => string.Equals(qf.Name, identityField.Name, StringComparison.OrdinalIgnoreCase)) &&
            fields.Any(f => string.Equals(f.Name, identityField.Name, StringComparison.OrdinalIgnoreCase)) &&
            fields.Any(f => !string.Equals(f.Name, identityField.Name, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Composes the statement that merges one row whose identity column is a qualifier. A row that carries an identity
        /// value (neither NULL nor 0) is upserted with that value. A row without it is inserted without the column, so the
        /// database generates the value; a clash with an existing row then fails instead of overwriting that row.
        /// </summary>
        private string BuildIdentityQualifiedMerge(string tableName,
            IEnumerable<Field> fields,
            IEnumerable<Field> qualifiers,
            IEnumerable<Field> updatableFields,
            DbField primaryField,
            DbField identityField,
            int index,
            string orderColumn)
        {
            var insertableFields = fields
                .Where(f => !string.Equals(f.Name, identityField.Name, StringComparison.OrdinalIgnoreCase))
                .AsList();
            var identityParameter = identityField.Name.AsParameter(index, DbSetting);
            var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);
            var returnValue = "NULL";

            if (keyColumn != null)
            {
                var databaseType = GetDatabaseType(keyColumn);
                returnValue = string.IsNullOrWhiteSpace(databaseType) ?
                    keyColumn.Name.AsQuoted(DbSetting) : $"CAST({keyColumn.Name.AsQuoted(DbSetting)} AS {databaseType})";
            }

            var returning = string.Concat("RETURNING ", returnValue, " AS ", "Result".AsQuoted(DbSetting),
                orderColumn == null ? string.Empty : ", " + orderColumn);
            var columns = "Result".AsQuoted(DbSetting) + (orderColumn == null ? string.Empty : ", " + "OrderColumn".AsQuoted(DbSetting));

            // A row without an identity value
            var generated = new QueryBuilder()
                .Clear()
                .Insert()
                .Into()
                .TableNameFrom(tableName, DbSetting)
                .OpenParen()
                .FieldsFrom(insertableFields, DbSetting)
                .CloseParen()
                .Select()
                .ParametersFrom(insertableFields, index, DbSetting)
                .WriteText(string.Concat("WHERE NULLIF(", identityParameter, ", 0) IS NULL"))
                .WriteText(returning)
                .GetString();

            // A row with an identity value
            var upserted = new QueryBuilder()
                .Clear()
                .Insert()
                .Into()
                .TableNameFrom(tableName, DbSetting)
                .OpenParen()
                .FieldsFrom(fields, DbSetting)
                .CloseParen()
                .WriteText("OVERRIDING SYSTEM VALUE")
                .Select()
                .ParametersFrom(fields, index, DbSetting)
                .WriteText(string.Concat("WHERE NULLIF(", identityParameter, ", 0) IS NOT NULL"))
                .OnConflict(qualifiers, DbSetting)
                .DoUpdate()
                .Set()
                .FieldsAndParametersFrom(updatableFields, index, DbSetting)
                .WriteText(returning)
                .GetString();

            return string.Concat("WITH G AS (", generated, "), U AS (", upserted, ") SELECT ", columns,
                " FROM G UNION ALL SELECT ", columns, " FROM U ;");
        }

        #endregion

        #region CreateMergeAll

        /// <summary>
        /// Creates a SQL Statement for merge-all operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields to be merged.</param>
        /// <param name="qualifiers">The list of the qualifier <see cref="Field"/> objects.</param>
        /// <param name="batchSize">The batch size of the operation.</param>
        /// <param name="primaryField">The primary field from the database.</param>
        /// <param name="identityField">The identity field from the database.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for merge operation.</returns>
        public override string CreateMergeAll(string tableName,
            IEnumerable<Field> fields,
            IEnumerable<Field> qualifiers = null,
            int batchSize = 10,
            DbField primaryField = null,
            DbField identityField = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);
            GuardHints(hints);
            GuardPrimary(primaryField);
            GuardIdentity(identityField);

            // Verify the fields
            if (fields?.Any() != true)
            {
                throw new EmptyException($"The list of fields cannot be null or empty.");
            }

            // Set the qualifiers
            if (qualifiers?.Any() != true && primaryField != null)
            {
                qualifiers = primaryField.AsField().AsEnumerable();
            }

            // Validate the qualifiers
            if (qualifiers?.Any() != true)
            {
                if (primaryField == null)
                {
                    throw new PrimaryFieldNotFoundException($"The is no primary field from the table '{tableName}' that can be used as qualifier.");
                }
                else
                {
                    throw new InvalidQualifiersException($"There are no defined qualifier fields.");
                }
            }

            // Initialize the builder
            var builder = new QueryBuilder();

            // Remove the qualifiers from the fields
            var updatableFields = fields
                .Where(f =>
                    qualifiers?.Any(qf => string.Equals(qf.Name, f.Name, StringComparison.OrdinalIgnoreCase)) != true)
                .AsList();

            // Variables needed
            var keyColumn = GetReturnKeyColumnAsDbField(primaryField, identityField);
            var returnValue = "NULL";

            // Key Column
            if (keyColumn != null)
            {
                var databaseType = GetDatabaseType(keyColumn);
                returnValue = string.IsNullOrWhiteSpace(databaseType) ?
                    keyColumn.Name.AsQuoted(DbSetting) : $"CAST({keyColumn.Name.AsQuoted(DbSetting)} AS {databaseType})";
            }

            if (IsIdentityQualified(fields, qualifiers, identityField))
            {
                return Enumerable.Range(0, batchSize)
                    .Select(index => BuildIdentityQualifiedMerge(tableName, fields, qualifiers, updatableFields,
                        primaryField, identityField, index,
                        $"{DbSetting.ParameterPrefix}__RepoDb_OrderColumn_{index}" + " AS " + "OrderColumn".AsQuoted(DbSetting)))
                    .Join(" ");
            }

            // Clear the builder
            builder.Clear();

            // Iterate the indexes
            for (var index = 0; index < batchSize; index++)
            {
                // Build the query
                builder
                    .Insert()
                    .Into()
                    .TableNameFrom(tableName, DbSetting)
                    .OpenParen()
                    .FieldsFrom(fields, DbSetting)
                    .CloseParen();

                // Override the system value
                if (identityField != null)
                {
                    builder.WriteText("OVERRIDING SYSTEM VALUE");
                }

                // Continue
                builder
                    .Values()
                    .OpenParen()
                    .ParametersFrom(fields, index, DbSetting)
                    .CloseParen()
                    .OnConflict(qualifiers, DbSetting)
                    .DoUpdate()
                    .Set()
                    .FieldsAndParametersFrom(updatableFields, index, DbSetting);

                // Get the string
                var sql = string.Concat("RETURNING ", returnValue, " AS ", "Result".AsQuoted(DbSetting), ", ",
                    $"{DbSetting.ParameterPrefix}__RepoDb_OrderColumn_{index}", " AS ", "OrderColumn".AsQuoted(DbSetting));

                // Set the result
                builder
                    .WriteText(sql);

                // End the builder
                builder.End();
            }

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region CreateQuery

        /// <summary>
        /// Creates a SQL Statement for query operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The list of fields.</param>
        /// <param name="where">The query expression.</param>
        /// <param name="orderBy">The list of fields for ordering.</param>
        /// <param name="top">The number of rows to be returned.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for query operation.</returns>
        public override string CreateQuery(string tableName,
            IEnumerable<Field> fields,
            QueryGroup where = null,
            IEnumerable<OrderField> orderBy = null,
            int? top = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);

            // Validate the hints
            GuardHints(hints);

            // There should be fields
            if (fields?.Any() != true)
            {
                throw new EmptyException($"The list of queryable fields must not be null for '{tableName}'.");
            }

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear()
                .Select()
                .FieldsFrom(fields, DbSetting)
                .From()
                .TableNameFrom(tableName, DbSetting)
                .WhereFrom(where, DbSetting)
                .OrderByFrom(orderBy, DbSetting);
            if (top > 0)
            {
                builder.Limit(top);
            }
            builder.End();

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region CreateSkipQuery

        /// <summary>
        /// Creates a SQL Statement for 'BatchQuery' operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <param name="fields">The mapping list of <see cref="Field"/> objects to be used.</param>
        /// <param name="skip">The number of rows to skip.</param>
        /// <param name="take">The number of rows per batch.</param>
        /// <param name="orderBy">The list of fields for ordering.</param>
        /// <param name="where">The query expression.</param>
        /// <param name="hints">The table hints to be used.</param>
        /// <returns>A sql statement for batch query operation.</returns>
        public override string CreateSkipQuery(string tableName,
            IEnumerable<Field> fields,
            int skip,
            int take,
            IEnumerable<OrderField> orderBy = null,
            QueryGroup where = null,
            string hints = null)
        {
            // Ensure with guards
            GuardTableName(tableName);

            // Validate the hints
            GuardHints(hints);

            // There should be fields
            if (fields?.Any() != true)
            {
                throw new EmptyException($"The list of queryable fields must not be null for '{tableName}'.");
            }

            // Validate order by
            if (orderBy == null || orderBy.Any() != true)
            {
                throw new EmptyException("The argument 'orderBy' is required.");
            }

            // Validate the skip
            if (skip < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(skip), "The rows skipped must be equals or greater than 0.");
            }

            // Validate the take
            if (take < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(take), "The rows per batch must be equals or greater than 1.");
            }

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear()
                .Select()
                .FieldsFrom(fields, DbSetting)
                .From()
                .TableNameFrom(tableName, DbSetting)
                .WhereFrom(where, DbSetting)
                .OrderByFrom(orderBy, DbSetting)
                .LimitOffset(take, skip)
                .End();

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region CreateTruncate

        /// <summary>
        /// Creates a SQL Statement for truncate operation.
        /// </summary>
        /// <param name="tableName">The name of the target table.</param>
        /// <returns>A sql statement for truncate operation.</returns>
        public override string CreateTruncate(string tableName)
        {
            // Ensure with guards
            GuardTableName(tableName);

            // Initialize the builder
            var builder = new QueryBuilder();

            // Build the query
            builder.Clear()
                .Truncate()
                .Table()
                .TableNameFrom(tableName, DbSetting)
                .WriteText("RESTART IDENTITY")
                .End();

            // Return the query
            return builder.GetString();
        }

        #endregion

        #region Helpers

        private string GetDatabaseType(DbField dbField)
        {
            var dbType = new ClientTypeToDbTypeResolver().Resolve(dbField.Type);
            return dbType.HasValue ?
                new DbTypeToPostgreSqlStringNameResolver().Resolve(dbType.Value) : null;
        }

        #endregion
    }
}
