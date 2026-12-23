#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Diagnostics.CodeAnalysis;
using RepoDb.Enumerations;
using RepoDb.Exceptions;
using RepoDb.Extensions;
using RepoDb.Interfaces;
using RepoDb.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace RepoDb
{
    /// <summary>
    /// Contains the extension methods for <see cref="IDbConnection"/> object.
    /// </summary>
    public static partial class DbConnectionExtension
    {
        #region Other Methods

        /// <summary>
        /// Creates a command object.
        /// </summary>
        /// <param name="connection">The connection to be used when creating a command object.</param>
        /// <param name="commandText">The value of the <see cref="IDbCommand.CommandText"/> property.</param>
        /// <param name="commandType">The value of the <see cref="IDbCommand.CommandType"/> property.</param>
        /// <param name="commandTimeout">The value of the <see cref="IDbCommand.CommandTimeout"/> property.</param>
        /// <param name="transaction">The value of the <see cref="IDbCommand.Transaction"/> property.</param>
        /// <returns>A command object instance containing the defined property values passed.</returns>
        public static IDbCommand CreateCommand(this IDbConnection connection,
            string commandText,
            CommandType? commandType = null,
            int? commandTimeout = null,
            IDbTransaction transaction = null)
        {
            var command = connection.CreateCommand();
            command.CommandText = commandText;
            command.Connection = connection;
            if (commandType != null)
            {
                command.CommandType = commandType.Value;
            }
            if (commandTimeout != null)
            {
                command.CommandTimeout = commandTimeout.Value;
            }
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            return command;
        }

        /// <summary>
        /// Ensures the connection object is open.
        /// </summary>
        /// <param name="connection">The connection to be opened.</param>
        /// <returns>The instance of the current connection object.</returns>
        public static IDbConnection EnsureOpen(this IDbConnection connection)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection));
            }

            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection;
        }

        /// <summary>
        /// Ensures the connection object is open in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection to be opened.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>The instance of the current connection object.</returns>
        public static async Task<IDbConnection> EnsureOpenAsync(this IDbConnection connection,
            CancellationToken cancellationToken = default)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection));
            }

            if (connection.State != ConnectionState.Open)
            {
                await ((DbConnection)connection).OpenAsync(cancellationToken).ConfigureAwait(false);
            }
            return connection;
        }

        #endregion

        #region ExecuteQuery

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the result back to an enumerable list of dynamic objects.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// An enumerable list of dynamic objects containing the converted results of the underlying <see cref="IDataReader"/> object.
        /// </returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static IEnumerable<dynamic> ExecuteQuery(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQueryInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static IEnumerable<dynamic> ExecuteQueryInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<IEnumerable<dynamic>>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            var result = (IEnumerable<dynamic>)null;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = command.ExecuteReader())
                {
                    result = DataReader.ToEnumerable(reader, dbFields, connection.GetDbSetting()).AsList();
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the result back to an enumerable list of dynamic objects.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// An enumerable list of dynamic objects containing the converted results of the underlying <see cref="IDataReader"/> object.
        /// </returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<IEnumerable<dynamic>> ExecuteQueryAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQueryAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<IEnumerable<dynamic>> ExecuteQueryAsyncInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<IEnumerable<dynamic>>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            // Variables
            IEnumerable<dynamic> result = null;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    result = await DataReader.ToEnumerableAsync(reader, dbFields, connection.GetDbSetting(), cancellationToken)
                        .ToListAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQuery<TResult>

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the result back to an enumerable list of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// An enumerable list of the target result type instances containing the converted results of the underlying <see cref="IDataReader"/> object.
        /// </returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static IEnumerable<TResult> ExecuteQuery<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQueryInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static IEnumerable<TResult> ExecuteQueryInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<IEnumerable<TResult>>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return ExecuteQueryInternalForDictionaryStringObject<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
            else
            {
                return ExecuteQueryInternalForType<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static IEnumerable<TResult> ExecuteQueryInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<IEnumerable<TResult>>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            var result = ExecuteQueryInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).WithType<TResult>();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static IEnumerable<TResult> ExecuteQueryInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<IEnumerable<TResult>>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            IEnumerable<TResult> result = null;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                using (var reader = command.ExecuteReader())
                {
                    result = DataReader.ToEnumerable<TResult>(reader, dbFields, connection.GetDbSetting()).AsList();
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryAsync<TResult>

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the result back to an enumerable list of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// An enumerable list of the target result type instances containing the converted results of the underlying <see cref="IDataReader"/> object.
        /// </returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<IEnumerable<TResult>> ExecuteQueryAsync<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQueryAsyncInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<IEnumerable<TResult>> ExecuteQueryAsyncInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<IEnumerable<TResult>>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return await ExecuteQueryAsyncInternalForDictionaryStringObject<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
            else
            {
                return await ExecuteQueryAsyncInternalForType<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<IEnumerable<TResult>> ExecuteQueryAsyncInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<IEnumerable<TResult>>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            var result = (await ExecuteQueryAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                cancellationToken: cancellationToken,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false)).WithType<TResult>();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<IEnumerable<TResult>> ExecuteQueryAsyncInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<IEnumerable<TResult>>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            IEnumerable<TResult> result = null;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    result = await DataReader.ToEnumerableAsync<TResult>(reader, dbFields, connection.GetDbSetting(), cancellationToken)
                        .ToListAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryFirst

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the first row of the result back to a dynamic object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// A dynamic object containing the converted result of the first row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>An <see cref="EmptyException"/> is thrown if the query did not return any row.</remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static dynamic ExecuteQueryFirst(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQueryFirstInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static dynamic ExecuteQueryFirstInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<object>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            object result = null;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = command.ExecuteReader())
                {
                    var found = false;

                    foreach (var item in DataReader.ToEnumerable(reader, dbFields, connection.GetDbSetting()))
                    {
                        result = item;
                        found = true;
                        break;
                    }

                    if (!found)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryFirstAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the first row of the result back to a dynamic object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// A dynamic object containing the converted result of the first row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>An <see cref="EmptyException"/> is thrown if the query did not return any row.</remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<dynamic> ExecuteQueryFirstAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQueryFirstAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<dynamic> ExecuteQueryFirstAsyncInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<object>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            // Variables
            object result = null;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    var found = false;

                    await foreach (var item in DataReader.ToEnumerableAsync(reader, dbFields, connection.GetDbSetting(), cancellationToken).ConfigureAwait(false))
                    {
                        result = item;
                        found = true;
                        break;
                    }

                    if (!found)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryFirst<TResult>

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the first row of the result back to an instance of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// An instance of the target result type containing the converted result of the first row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>An <see cref="EmptyException"/> is thrown if the query did not return any row.</remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static TResult ExecuteQueryFirst<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQueryFirstInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static TResult ExecuteQueryFirstInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return ExecuteQueryFirstInternalForDictionaryStringObject<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
            else
            {
                return ExecuteQueryFirstInternalForType<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static TResult ExecuteQueryFirstInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            object row = ExecuteQueryFirstInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            var result = new object[] { row }.WithType<TResult>().First();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static TResult ExecuteQueryFirstInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            TResult result = default;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                using (var reader = command.ExecuteReader())
                {
                    var found = false;

                    foreach (var item in DataReader.ToEnumerable<TResult>(reader, dbFields, connection.GetDbSetting()))
                    {
                        result = item;
                        found = true;
                        break;
                    }

                    if (!found)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryFirstAsync<TResult>

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the first row of the result back to an instance of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// An instance of the target result type containing the converted result of the first row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>An <see cref="EmptyException"/> is thrown if the query did not return any row.</remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<TResult> ExecuteQueryFirstAsync<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQueryFirstAsyncInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<TResult> ExecuteQueryFirstAsyncInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return await ExecuteQueryFirstAsyncInternalForDictionaryStringObject<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
            else
            {
                return await ExecuteQueryFirstAsyncInternalForType<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<TResult> ExecuteQueryFirstAsyncInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            object row = await ExecuteQueryFirstAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                cancellationToken: cancellationToken,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            var result = new object[] { row }.WithType<TResult>().First();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<TResult> ExecuteQueryFirstAsyncInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryFirst,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            TResult result = default;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    var found = false;

                    await foreach (var item in DataReader.ToEnumerableAsync<TResult>(reader, dbFields, connection.GetDbSetting(), cancellationToken).ConfigureAwait(false))
                    {
                        result = item;
                        found = true;
                        break;
                    }

                    if (!found)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQuerySingle

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the single row of the result back to a dynamic object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// A dynamic object containing the converted result of the single row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>
        /// An <see cref="EmptyException"/> is thrown if the query did not return any row.
        /// A <see cref="MultipleRowsFoundException"/> is thrown if the query returned more than one row.
        /// </remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static dynamic ExecuteQuerySingle(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQuerySingleInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static dynamic ExecuteQuerySingleInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<object>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            object result = null;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = command.ExecuteReader())
                {
                    var count = 0;

                    foreach (var item in DataReader.ToEnumerable(reader, dbFields, connection.GetDbSetting()))
                    {
                        result = item;
                        count++;
                        if (count > 1)
                        {
                            break;
                        }
                    }

                    if (count == 0)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                    if (count > 1)
                    {
                        throw new MultipleRowsFoundException("More than one row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQuerySingleAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the single row of the result back to a dynamic object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The dynamic object to be used as parameter. This object must contain all the values for all the parameters
        /// defined in the <see cref="IDbCommand.CommandText"/> property.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// A dynamic object containing the converted result of the single row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>
        /// An <see cref="EmptyException"/> is thrown if the query did not return any row.
        /// A <see cref="MultipleRowsFoundException"/> is thrown if the query returned more than one row.
        /// </remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<dynamic> ExecuteQuerySingleAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQuerySingleAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<dynamic> ExecuteQuerySingleAsyncInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<object>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            // Variables
            object result = null;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    var count = 0;

                    await foreach (var item in DataReader.ToEnumerableAsync(reader, dbFields, connection.GetDbSetting(), cancellationToken).ConfigureAwait(false))
                    {
                        result = item;
                        count++;
                        if (count > 1)
                        {
                            break;
                        }
                    }

                    if (count == 0)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                    if (count > 1)
                    {
                        throw new MultipleRowsFoundException("More than one row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQuerySingle<TResult>

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the single row of the result back to an instance of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>
        /// An instance of the target result type containing the converted result of the single row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>
        /// An <see cref="EmptyException"/> is thrown if the query did not return any row.
        /// A <see cref="MultipleRowsFoundException"/> is thrown if the query returned more than one row.
        /// </remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static TResult ExecuteQuerySingle<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQuerySingleInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static TResult ExecuteQuerySingleInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return ExecuteQuerySingleInternalForDictionaryStringObject<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
            else
            {
                return ExecuteQuerySingleInternalForType<TResult>(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    cacheKey: cacheKey,
                    cacheItemExpiration: cacheItemExpiration,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    cache: cache,
                    trace: trace,
                    tableName: tableName,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static TResult ExecuteQuerySingleInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            object row = ExecuteQuerySingleInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            var result = new object[] { row }.WithType<TResult>().First();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static TResult ExecuteQuerySingleInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                DbFieldCache.Get(connection, tableName, transaction, enableValidation: false) : null;

            // Execute the actual method
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Variables
            TResult result = default;

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                using (var reader = command.ExecuteReader())
                {
                    var count = 0;

                    foreach (var item in DataReader.ToEnumerable<TResult>(reader, dbFields, connection.GetDbSetting()))
                    {
                        result = item;
                        count++;
                        if (count > 1)
                        {
                            break;
                        }
                    }

                    if (count == 0)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                    if (count > 1)
                    {
                        throw new MultipleRowsFoundException("More than one row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQuerySingleAsync<TResult>

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// converts the single row of the result back to an instance of the target result type.
        /// </summary>
        /// <typeparam name="TResult">The type of the result.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>
        /// An instance of the target result type containing the converted result of the single row returned by the underlying <see cref="IDataReader"/> object.
        /// </returns>
        /// <remarks>
        /// An <see cref="EmptyException"/> is thrown if the query did not return any row.
        /// A <see cref="MultipleRowsFoundException"/> is thrown if the query returned more than one row.
        /// </remarks>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<TResult> ExecuteQuerySingleAsync<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQuerySingleAsyncInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                tableName: ClassMappedNameCache.Get<TResult>(),
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<TResult> ExecuteQuerySingleAsyncInternal<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Variables
            var typeOfResult = typeof(TResult);

            // Identify
            if (TypeCache.Get(typeOfResult).IsDictionaryStringObject() || typeOfResult.IsObjectType())
            {
                return await ExecuteQuerySingleAsyncInternalForDictionaryStringObject<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
            else
            {
                return await ExecuteQuerySingleAsyncInternalForType<TResult>(connection: connection,
                   commandText: commandText,
                   param: param,
                   commandType: commandType,
                   cacheKey: cacheKey,
                   cacheItemExpiration: cacheItemExpiration,
                   commandTimeout: commandTimeout,
                   traceKey: traceKey,
                   transaction: transaction,
                   cache: cache,
                   trace: trace,
                   cancellationToken: cancellationToken,
                   tableName: tableName,
                   skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<TResult> ExecuteQuerySingleAsyncInternalForDictionaryStringObject<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // Call
            object row = await ExecuteQuerySingleAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: null,
                cacheItemExpiration: null,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cache: null,
                cancellationToken: cancellationToken,
                tableName: tableName,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            var result = new object[] { row }.WithType<TResult>().First();

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="tableName"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static async Task<TResult> ExecuteQuerySingleAsyncInternalForType<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQuerySingle,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default,
            string tableName = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            // DB Fields
            var dbFields = !string.IsNullOrWhiteSpace(tableName) ?
                await DbFieldCache.GetAsync(connection, tableName, transaction, enableValidation: false, cancellationToken).ConfigureAwait(false) : null;

            // Execute the actual method
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: typeof(TResult),
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            TResult result = default;

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return result;
                }

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    var count = 0;

                    await foreach (var item in DataReader.ToEnumerableAsync<TResult>(reader, dbFields, connection.GetDbSetting(), cancellationToken).ConfigureAwait(false))
                    {
                        result = item;
                        count++;
                        if (count > 1)
                        {
                            break;
                        }
                    }

                    if (count == 0)
                    {
                        throw new EmptyException("No row was found for the given query.");
                    }
                    if (count > 1)
                    {
                        throw new MultipleRowsFoundException("More than one row was found for the given query.");
                    }
                }
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteQueryMultiple(Results)

        /// <summary>
        /// Execute the multiple SQL statements from the database.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>An instance of <see cref="QueryMultipleExtractor"/> used to extract the results.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static QueryMultipleExtractor ExecuteQueryMultiple(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryMultiple,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteQueryMultipleInternal(connection,
                commandText,
                param,
                commandType,
                cacheKey,
                cacheItemExpiration,
                traceKey,
                commandTimeout,
                transaction,
                cache,
                trace,
isDisposeConnection: false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="isDisposeConnection"></param>
        /// <returns></returns>
        internal static QueryMultipleExtractor ExecuteQueryMultipleInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryMultiple,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            bool isDisposeConnection = false)
        {
            IDataReader reader = null;

            // Get Cache
            if (cacheKey == null || cache?.Contains(cacheKey) != true)
            {
                // Call
                reader = ExecuteReaderInternal(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    trace: trace,
                    entityType: null,
                    dbFields: null,
                    skipCommandArrayParametersCheck: false);
            }

            // Return
            return new QueryMultipleExtractor((DbConnection)connection,
                (DbDataReader)reader,
                param,
                cacheKey,
                cacheItemExpiration,
                cache,
                isDisposeConnection);
        }

        #endregion

        #region ExecuteQueryMultipleAsync(Results)

        /// <summary>
        /// Execute the multiple SQL statements from the database in an asynchronous way.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>An instance of <see cref="QueryMultipleExtractor"/> used to extract the results.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<QueryMultipleExtractor> ExecuteQueryMultipleAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryMultiple,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteQueryMultipleAsyncInternal(connection,
                commandText,
                param,
                commandType,
                cacheKey,
                cacheItemExpiration,
                traceKey,
                commandTimeout,
                transaction,
                cache,
                trace,
isDisposeConnection: false,
                cancellationToken);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="isDisposeConnection"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static async Task<QueryMultipleExtractor> ExecuteQueryMultipleAsyncInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteQueryMultiple,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            bool isDisposeConnection = false,
            CancellationToken cancellationToken = default)
        {
            IDataReader reader = null;

            // Get Cache
            if (cacheKey == null || cache?.Contains(cacheKey) != true)
            {
                // Call
                reader = await ExecuteReaderAsyncInternal(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    traceKey: traceKey,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    trace: trace,
                    cancellationToken: cancellationToken,
                    entityType: null,
                    dbFields: null,
                    skipCommandArrayParametersCheck: false).ConfigureAwait(false);
            }

            // Return
            return new QueryMultipleExtractor((DbConnection)connection,
                (DbDataReader)reader,
                param,
                cacheKey,
                cacheItemExpiration,
                cache,
                isDisposeConnection,
                cancellationToken);
        }

        #endregion

        #region ExecuteReader

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// returns the instance of the data reader.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <return>The instance of the <see cref="IDataReader"/> object.</return>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static IDataReader ExecuteReader(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string traceKey = TraceKeys.ExecuteReader,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ITrace trace = null)
        {
            return ExecuteReaderInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="trace"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="beforeExecutionCallback"></param>
        /// <returns></returns>
        internal static IDataReader ExecuteReaderInternal(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ITrace trace,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck,
            Func<DbCommand, TraceResult> beforeExecutionCallback = null)
        {
            // Variables
            var setting = DbSettingMapper.Get(connection);
            var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            var hasError = false;

            // Ensure the DbCommand disposal
            try
            {
                // A hacky solution for other operations (i.e.: QueryMultiple)
                var traceResult = beforeExecutionCallback?.Invoke(command);

                // Before Execution
                traceResult ??= Tracer
                    .InvokeBeforeExecution(traceKey, trace, command);


                // Execution: the after-execution trace is always invoked, with the error if the execution has failed.
                // Only the execution is guarded, so the trace is told once, and the error is always thrown back to the caller
                DbDataReader reader = null;
                Exception error = null;
                try
                {
                    // Silent cancellation
                    if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                    {
                        return default;
                    }

                    reader = command.ExecuteReader();
                }
                catch (Exception e)
                {
                    error = e;
                    throw;
                }
                finally
                {
                    // After Execution
                    if (beforeExecutionCallback == null)
                    {
                        Tracer.InvokeAfterExecution(traceResult,
                            trace,
                            reader,
                            error);
                    }
                }

                // Set the output parameters
                SetOutputParameters(param);

                // Return
                return reader;
            }
            catch
            {
                hasError = true;
                throw;
            }
            finally
            {
                if (setting?.IsExecuteReaderDisposable == true || hasError)
                {
                    command.Dispose();
                }
            }
        }

        #endregion

        #region ExecuteReaderAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteReader(CommandBehavior)"/> and
        /// returns the instance of the data reader.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <return>The instance of the <see cref="IDataReader"/> object.</return>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<IDataReader> ExecuteReaderAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string traceKey = TraceKeys.ExecuteReader,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteReaderAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="beforeExecutionCallbackAsync"></param>
        /// <returns></returns>
        internal static async Task<IDataReader> ExecuteReaderAsyncInternal(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ITrace trace,
            CancellationToken cancellationToken,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck,
            Func<DbCommand, CancellationToken, Task<TraceResult>> beforeExecutionCallbackAsync = null)
        {
            // Variables
            var setting = connection.GetDbSetting();
            var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);
            var hasError = false;

            // Ensure the DbCommand disposal
            try
            {
                TraceResult traceResult = null;

                // A hacky solution for other operations (i.e.: QueryMultipleAsync)
                if (beforeExecutionCallbackAsync != null)
                {
                    traceResult = await beforeExecutionCallbackAsync(command, cancellationToken).ConfigureAwait(false);
                }

                // Before Execution
                traceResult ??= await Tracer
                    .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


                // Execution: the after-execution trace is always invoked, with the error if the execution has failed.
                // Only the execution is guarded, so the trace is told once, and the error is always thrown back to the caller
                DbDataReader reader = null;
                Exception error = null;
                try
                {
                    // Silent cancellation
                    if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                    {
                        return default;
                    }

                    reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (Exception e)
                {
                    error = e;
                    throw;
                }
                finally
                {
                    // After Execution: a token that has been cancelled must not stop the trace from recording the failure
                    if (beforeExecutionCallbackAsync == null)
                    {
                        await Tracer.InvokeAfterExecutionAsync(traceResult,
                            trace,
                            reader,
                            cancellationToken,
                            error).ConfigureAwait(false);
                    }
                }

                // Set the output parameters
                SetOutputParameters(param);

                // Return
                return reader;
            }
            catch
            {
                hasError = true;
                throw;
            }
            finally
            {
                if (setting.IsExecuteReaderDisposable || hasError)
                {
                    command.Dispose();
                }
            }
        }

        #endregion

        #region ExecuteNonQuery

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteNonQuery"/> and
        /// returns the number of affected rows during the execution.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>The number of rows affected by the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static int ExecuteNonQuery(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string traceKey = TraceKeys.ExecuteNonQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ITrace trace = null)
        {
            return ExecuteNonQueryInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="trace"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static int ExecuteNonQueryInternal(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ITrace trace,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck)
        {
            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            var result = 0;
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                result = command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteNonQueryAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteNonQuery"/> and
        /// returns the number of affected rows during the execution.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>The number of rows affected by the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<int> ExecuteNonQueryAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string traceKey = TraceKeys.ExecuteNonQuery,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteNonQueryAsyncInternal(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                trace: trace,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        internal static async Task<int> ExecuteNonQueryAsyncInternal(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ITrace trace,
            CancellationToken cancellationToken,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck)
        {
            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            var result = 0;
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                result = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution: a token that has been cancelled must not stop the trace from recording the failure
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteScalar

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteScalar"/> and
        /// returns the first occurrence value (first column of first row) of the execution.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>An object that holds the first occurrence value (first column of first row) of the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static object ExecuteScalar(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteScalar,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteScalarInternal<object>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false,
                forceAutomaticConversion: false);
        }

        #endregion

        #region ExecuteScalarAsync

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteScalar"/> and
        /// returns the first occurrence value (first column of first row) of the execution.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>An object that holds the first occurrence value (first column of first row) of the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<object> ExecuteScalarAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteScalar,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteScalarAsyncInternal<object>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false,
                forceAutomaticConversion: false);
        }

        #endregion

        #region ExecuteScalar<TResult>

        /// <summary>
        /// Executes a SQL statement from the database. It uses the underlying method of <see cref="IDbCommand.ExecuteScalar"/> and
        /// returns the first occurrence value (first column of first row) of the execution.
        /// </summary>
        /// <typeparam name="TResult">The target return type.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <returns>A first occurrence value (first column of first row) of the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static TResult ExecuteScalar<TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteScalar,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null)
        {
            return ExecuteScalarInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false,
                forceAutomaticConversion: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="forceAutomaticConversion"></param>
        /// <returns></returns>
        internal static TResult ExecuteScalarInternal<TResult>(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            string cacheKey,
            int? cacheItemExpiration,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ICache cache,
            ITrace trace,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck,
            bool forceAutomaticConversion)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = cache.Get<TResult>(cacheKey, throwException: false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            using var command = CreateDbCommandForExecution(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);

            // Before Execution
            var traceResult = Tracer
                .InvokeBeforeExecution(traceKey, trace, command);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            var result = default(TResult);
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                result = Converter.ToType<TResult>(command.ExecuteScalar(), forceAutomaticConversion);
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution
                Tracer
                    .InvokeAfterExecution(traceResult, trace, result, error);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                cache.Add(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region ExecuteScalarAsync<TResult>

        /// <summary>
        /// Executes a SQL statement from the database in an asynchronous way. It uses the underlying method of <see cref="IDbCommand.ExecuteScalar"/> and
        /// returns the first occurrence value (first column of first row) of the execution.
        /// </summary>
        /// <typeparam name="TResult">The target return type.</typeparam>
        /// <param name="connection">The connection object to be used.</param>
        /// <param name="commandText">The command text to be used.</param>
        /// <param name="param">
        /// The parameters/values defined in the <see cref="IDbCommand.CommandText"/> property. Supports a dynamic object, <see cref="IDictionary{TKey, TValue}"/>,
        /// <see cref="ExpandoObject"/>, <see cref="QueryField"/>, <see cref="QueryGroup"/> and an enumerable of <see cref="QueryField"/> objects.
        /// </param>
        /// <param name="commandType">The command type to be used.</param>
        /// <param name="cacheKey">
        /// The key to the cache item. By setting this argument, it will return the item from the cache if present, otherwise it will query the database.
        /// This will only work if the 'cache' argument is set.
        /// </param>
        /// <param name="cacheItemExpiration">The expiration in minutes of the cache item.</param>
        /// <param name="traceKey">The tracing key to be used.</param>
        /// <param name="commandTimeout">The command timeout in seconds to be used.</param>
        /// <param name="transaction">The transaction to be used.</param>
        /// <param name="cache">The cache object to be used.</param>
        /// <param name="trace">The trace object to be used.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> object to be used during the asynchronous operation.</param>
        /// <returns>A first occurrence value (first column of first row) of the execution.</returns>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static Task<TResult> ExecuteScalarAsync<TResult>(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            string cacheKey = null,
            int? cacheItemExpiration = Constant.DefaultCacheItemExpirationInMinutes,
            string traceKey = TraceKeys.ExecuteScalar,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            ICache cache = null,
            ITrace trace = null,
            CancellationToken cancellationToken = default)
        {
            return ExecuteScalarAsyncInternal<TResult>(connection: connection,
                commandText: commandText,
                param: param,
                commandType: commandType,
                cacheKey: cacheKey,
                cacheItemExpiration: cacheItemExpiration,
                traceKey: traceKey,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cache: cache,
                trace: trace,
                cancellationToken: cancellationToken,
                entityType: null,
                dbFields: null,
                skipCommandArrayParametersCheck: false,
                forceAutomaticConversion: false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="cacheItemExpiration"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="traceKey"></param>
        /// <param name="transaction"></param>
        /// <param name="cache"></param>
        /// <param name="trace"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="forceAutomaticConversion"></param>
        /// <returns></returns>
        internal static async Task<TResult> ExecuteScalarAsyncInternal<TResult>(this IDbConnection connection,
            string commandText,
            object param,
            CommandType? commandType,
            string cacheKey,
            int? cacheItemExpiration,
            int? commandTimeout,
            string traceKey,
            IDbTransaction transaction,
            ICache cache,
            ITrace trace,
            CancellationToken cancellationToken,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields,
            bool skipCommandArrayParametersCheck,
            bool forceAutomaticConversion)
        {
            // Get Cache
            if (cache != null && cacheKey != null)
            {
                var item = await cache.GetAsync<TResult>(cacheKey, throwException: false, cancellationToken).ConfigureAwait(false);
                if (item != null)
                {
                    return item.Value;
                }
            }

            using var command = await CreateDbCommandForExecutionAsync(connection: connection,
                commandText: commandText,
                traceKey: traceKey,
                trace: trace,
                param: param,
                commandType: commandType,
                commandTimeout: commandTimeout,
                transaction: transaction,
                cancellationToken: cancellationToken,
                entityType: entityType,
                dbFields: dbFields,
                skipCommandArrayParametersCheck: skipCommandArrayParametersCheck).ConfigureAwait(false);

            // Before Execution
            var traceResult = await Tracer
                .InvokeBeforeExecutionAsync(traceKey, trace, command, cancellationToken).ConfigureAwait(false);


            // Execution: the after-execution trace is always invoked, with the error if the execution has failed,
            // and the error is always thrown back to the caller
            var result = default(TResult);
            Exception error = null;
            try
            {
                // Silent cancellation
                if (traceResult?.CancellableTraceLog?.IsCancelled == true)
                {
                    return default;
                }

                result = Converter.ToType<TResult>(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false), forceAutomaticConversion);
            }
            catch (Exception e)
            {
                error = e;
                throw;
            }
            finally
            {
                // After Execution: a token that has been cancelled must not stop the trace from recording the failure
                await Tracer
                    .InvokeAfterExecutionAsync(traceResult, trace, result, error == null ? cancellationToken : CancellationToken.None, error).ConfigureAwait(false);
            }

            // Set Cache
            if (cache != null && cacheKey != null)
            {
                await cache.AddAsync(cacheKey, result, cacheItemExpiration.GetValueOrDefault(), throwException: false, cancellationToken).ConfigureAwait(false);
            }

            // Set the output parameters
            SetOutputParameters(param);

            // Return
            return result;
        }

        #endregion

        #region Mapped Operations

        /// <summary>
        /// Gets the associated <see cref="IDbSetting"/> object that is currently mapped on the target <see cref="IDbConnection"/> object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <returns>An instance of the mapped <see cref="IDbSetting"/> object.</returns>
        public static IDbSetting GetDbSetting(this IDbConnection connection)
        {
            // Check the connection
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection), "The connection object cannot be null.");
            }

            // Get the setting
            var setting = DbSettingMapper.Get(connection);

            // Check the presence
            if (setting == null)
            {
                ThrowMissingMappingException("setting", connection.GetType());
            }

            // Return the validator
            return setting;
        }

        /// <summary>
        /// Gets the associated <see cref="IDbHelper"/> object that is currently mapped on the target <see cref="IDbConnection"/> object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <returns>An instance of the mapped <see cref="IDbHelper"/> object.</returns>
        public static IDbHelper GetDbHelper(this IDbConnection connection)
        {
            // Check the connection
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection), "The connection object cannot be null.");
            }

            // Get the setting
            var helper = DbHelperMapper.Get(connection);

            // Check the presence
            if (helper == null)
            {
                ThrowMissingMappingException("helper", connection.GetType());
            }

            // Return the validator
            return helper;
        }

        /// <summary>
        /// Gets the associated <see cref="IStatementBuilder"/> object that is currently mapped on the target <see cref="IDbConnection"/> object.
        /// </summary>
        /// <param name="connection">The connection object to be used.</param>
        /// <returns>An instance of the mapped <see cref="IStatementBuilder"/> object.</returns>
        public static IStatementBuilder GetStatementBuilder(this IDbConnection connection)
        {
            // Check the connection
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection), "The connection object cannot be null.");
            }

            // Get the setting
            var statementBuilder = StatementBuilderMapper.Get(connection);

            // Check the presence
            if (statementBuilder == null)
            {
                ThrowMissingMappingException("statement builder", connection.GetType());
            }

            // Return the validator
            return statementBuilder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="connectionType"></param>
        private static void ThrowMissingMappingException(string property,
            Type connectionType)
        {
            throw new MissingMappingException($"There is no database {property} mapping found for '{connectionType.FullName}'. Make sure to install the correct extension library and call the bootstrapper method. You can also visit the library's installation page (https://repodb.net/tutorial/installation).");
        }

        #endregion

        #region Helper Methods

        #region DbParameters

        /// <summary>
        ///
        /// </summary>
        /// <param name="param"></param>
        internal static void SetOutputParameters(object param)
        {
            if (param is QueryGroup group)
            {
                SetOutputParameters(group);
            }
            else if (param is IEnumerable<QueryField> fields)
            {
                SetOutputParameters(fields);
            }
            else if (param is QueryField field)
            {
                SetOutputParameter(field);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="queryGroup"></param>
        internal static void SetOutputParameters(QueryGroup queryGroup)
        {
            SetOutputParameters(queryGroup.GetFields(traverse: true));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="queryFields"></param>
        internal static void SetOutputParameters(IEnumerable<QueryField> queryFields)
        {
            if (queryFields?.Any() != true)
            {
                return;
            }
            foreach (var queryField in queryFields.Where(e => e.DbParameter?.Direction != ParameterDirection.Input))
            {
                SetOutputParameter(queryField);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="queryField"></param>
        internal static void SetOutputParameter(QueryField queryField)
        {
            if (queryField == null)
            {
                return;
            }
            queryField.Parameter.SetValue(queryField.GetValue());
        }

        #endregion

        #region Order Columns

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="command"></param>
        /// <param name="entities"></param>
        private static void AddOrderColumnParameters<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(DbCommand command,
            IEnumerable<TEntity> entities)
            where TEntity : class
        {
            var index = 0;
            foreach (var item in entities)
            {
                var parameter = command.CreateParameter($"__RepoDb_OrderColumn_{index}", index, DbType.Int32);
                parameter.Direction = ParameterDirection.Input;
                parameter.Size = 4;
                parameter.Precision = 10;
                parameter.Scale = 0;
                command.Parameters.Add(parameter);
                index++;
            }
        }

        #endregion

        #region GetAndGuardPrimaryKeyOrIdentityKey

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKey([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            IDbConnection connection,
            IDbTransaction transaction)
        {
            return GetAndGuardPrimaryKeyOrIdentityKey(connection, ClassMappedNameCache.Get(entityType),
                transaction, entityType);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="transaction"></param>
        /// <param name="entityType"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKey(IDbConnection connection,
            string tableName,
            IDbTransaction transaction,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType)
        {
            var dbFields = DbFieldCache.Get(connection, tableName, transaction);
            var key = GetAndGuardPrimaryKeyOrIdentityKey(entityType, dbFields) ?? GetPrimaryOrIdentityKey(entityType);
            return GetAndGuardPrimaryKeyOrIdentityKey(tableName, key);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        internal static DbField GetAndGuardPrimaryKeyOrIdentityKey(IDbConnection connection,
            string tableName,
            IDbTransaction transaction)
        {
            var dbFields = DbFieldCache.Get(connection, tableName, transaction);
            var dbField = dbFields?.GetPrimary() ?? dbFields?.GetIdentity();
            return GetAndGuardPrimaryKeyOrIdentityKey(tableName, dbField);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static Task<Field> GetAndGuardPrimaryKeyOrIdentityKeyAsync([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            IDbConnection connection,
            IDbTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            return GetAndGuardPrimaryKeyOrIdentityKeyAsync(connection, ClassMappedNameCache.Get(entityType),
                transaction, entityType, cancellationToken);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="transaction"></param>
        /// <param name="entityType"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static async Task<Field> GetAndGuardPrimaryKeyOrIdentityKeyAsync(IDbConnection connection,
            string tableName,
            IDbTransaction transaction,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            CancellationToken cancellationToken = default)
        {
            var dbFields = await DbFieldCache.GetAsync(connection, tableName, transaction, cancellationToken).ConfigureAwait(false);
            var property = GetAndGuardPrimaryKeyOrIdentityKey(entityType, dbFields) ?? GetPrimaryOrIdentityKey(entityType);
            return GetAndGuardPrimaryKeyOrIdentityKey(tableName, property);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static async Task<DbField> GetAndGuardPrimaryKeyOrIdentityKeyAsync(IDbConnection connection,
            string tableName,
            IDbTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            var dbFields = await DbFieldCache.GetAsync(connection, tableName, transaction, cancellationToken).ConfigureAwait(false);
            var dbField = dbFields?.GetPrimary() ?? dbFields?.GetIdentity();
            return GetAndGuardPrimaryKeyOrIdentityKey(tableName, dbField);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="dbField"></param>
        /// <returns></returns>
        internal static DbField GetAndGuardPrimaryKeyOrIdentityKey(string tableName,
            DbField dbField)
        {
            return dbField ?? throw GetKeyFieldNotFoundException(tableName);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKey(string tableName,
            Field field)
        {
            return field ?? throw GetKeyFieldNotFoundException(tableName);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKey([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields)
        {
            return entityType == null ? null :
                TypeCache.Get(entityType).IsDictionaryStringObject() ?
                GetAndGuardPrimaryKeyOrIdentityKeyForDictionaryStringObject(entityType, dbFields) :
                GetAndGuardPrimaryKeyOrIdentityKeyForEntity(entityType, dbFields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKeyForDictionaryStringObject(Type type,
            DbFieldCollection dbFields)
        {
            // Primary/Identity
            var dbField = dbFields?.GetPrimary() ??
                dbFields?.GetIdentity() ??
                dbFields?.GetByName("Id");

            // Return
            if (dbField == null)
            {
                throw GetKeyFieldNotFoundException(type);
            }

            // Return
            return dbField?.AsField();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        internal static Field GetAndGuardPrimaryKeyOrIdentityKeyForEntity([DynamicallyAccessedMembers(Trimming.Entity)] Type type,
            DbFieldCollection dbFields)
        {
            // Properties
            var properties = PropertyCache.Get(type) ?? type.GetClassProperties();
            var property = (ClassProperty)null;

            // Primary
            if (property == null)
            {
                var dbField = dbFields?.GetPrimary();
                property = properties?.FirstOrDefault(p =>
                     string.Equals(p.GetMappedName(), dbField?.Name, StringComparison.OrdinalIgnoreCase)) ??
                     PrimaryCache.Get(type);
            }

            // Identity
            if (property == null)
            {
                var dbField = dbFields?.GetIdentity();
                property = properties?.FirstOrDefault(p =>
                     string.Equals(p.GetMappedName(), dbField?.Name, StringComparison.OrdinalIgnoreCase)) ??
                     PrimaryCache.Get(type);
            }

            // Return
            if (property == null)
            {
                throw GetKeyFieldNotFoundException(type);
            }

            // Return
            return property?.AsField();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        internal static KeyFieldNotFoundException GetKeyFieldNotFoundException(string context)
        {
            return new KeyFieldNotFoundException($"No primary key found at the '{context}'.");
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static KeyFieldNotFoundException GetKeyFieldNotFoundException(Type type)
        {
            return new KeyFieldNotFoundException($"No primary key found at the target table and also to the given '{type.FullName}' object.");
        }

        #endregion

        #region WhatToQueryGroup

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="what"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] T>(this IDbConnection connection,
            string tableName,
            T what,
            IDbTransaction transaction)
        {
            if (what == null)
            {
                return null;
            }
            var queryGroup = WhatToQueryGroup<T>(what);
            if (queryGroup == null)
            {
                var whatType = TypeExtension.GetRuntimeType<T>(what);
                var cachedType = TypeCache.Get(whatType);
                if (cachedType.IsClassType() || cachedType.IsAnonymousType())
                {
                    var field = GetAndGuardPrimaryKeyOrIdentityKey(connection, tableName, transaction, whatType);
                    queryGroup = WhatToQueryGroup<T>(field, what);
                }
                else
                {
                    var dbField = GetAndGuardPrimaryKeyOrIdentityKey(connection, tableName, transaction);
                    queryGroup = WhatToQueryGroup<T>(dbField, what);
                }
            }
            return queryGroup;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="what"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static async Task<QueryGroup> WhatToQueryGroupAsync<[DynamicallyAccessedMembers(Trimming.Entity)] T>(this IDbConnection connection,
            string tableName,
            T what,
            IDbTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            if (what == null)
            {
                return null;
            }
            var queryGroup = WhatToQueryGroup<T>(what);
            if (queryGroup == null)
            {
                var whatType = TypeExtension.GetRuntimeType<T>(what);
                var cachedType = TypeCache.Get(whatType);
                if (cachedType.IsClassType() || cachedType.IsAnonymousType())
                {
                    var field = await GetAndGuardPrimaryKeyOrIdentityKeyAsync(connection, tableName, transaction, whatType, cancellationToken).ConfigureAwait(false);
                    queryGroup = WhatToQueryGroup<T>(field, what);
                }
                else
                {
                    var dbField = await GetAndGuardPrimaryKeyOrIdentityKeyAsync(connection, tableName, transaction, cancellationToken).ConfigureAwait(false);
                    queryGroup = WhatToQueryGroup<T>(dbField, what);
                }
            }
            return queryGroup;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tableName"></param>
        /// <param name="what"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] T>(string tableName,
            T what,
            IEnumerable<DbField> dbFields)
        {
            var key = dbFields?.FirstOrDefault(p => p.IsPrimary) ?? dbFields?.FirstOrDefault(p => p.IsIdentity);
            if (key == null)
            {
                throw new KeyFieldNotFoundException($"No primary key and identity key found at the table '{tableName}'.");
            }
            else
            {
                return WhatToQueryGroup(key, what);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="connection"></param>
        /// <param name="what"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            IDbConnection connection,
            object what,
            IDbTransaction transaction)
        {
            if (what == null)
            {
                return null;
            }
            var queryGroup = WhatToQueryGroup(what);
            if (queryGroup != null)
            {
                return queryGroup;
            }
            var key = GetAndGuardPrimaryKeyOrIdentityKey(entityType, connection, transaction);
            return WhatToQueryGroup(key, what);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="connection"></param>
        /// <param name="what"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        internal static async Task<QueryGroup> WhatToQueryGroupAsync([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            IDbConnection connection,
            object what,
            IDbTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            if (what == null)
            {
                return null;
            }
            var queryGroup = WhatToQueryGroup(what);
            if (queryGroup != null)
            {
                return queryGroup;
            }
            var key = await GetAndGuardPrimaryKeyOrIdentityKeyAsync(entityType, connection, transaction, cancellationToken).ConfigureAwait(false);
            return WhatToQueryGroup(key, what);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dbField"></param>
        /// <param name="what"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] T>(DbField dbField,
            T what)
        {
            if (what == null)
            {
                return null;
            }
            var type = typeof(T);
            var properties = PropertyCache.Get(type) ?? type.GetClassProperties();
            var property = properties?
                .FirstOrDefault(p => string.Equals(p.GetMappedName(), dbField.Name, StringComparison.OrdinalIgnoreCase));
            if (property != null)
            {
                return WhatToQueryGroup<T>(property.AsField(), what);
            }
            else
            {
                return new QueryGroup(new QueryField(dbField.Name, what));
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="what"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] T>(Field field,
            T what)
        {
            var type = typeof(T);
            if (field == null)
            {
                throw new KeyFieldNotFoundException($"No primary key and identity key found at the type '{type.FullName}'.");
            }
            if (TypeCache.Get(type).IsClassType())
            {
                var classProperty = PropertyCache.Get(typeof(T), field, includeMappings: true);
                return new QueryGroup(classProperty?.PropertyInfo.AsQueryField(what));
            }
            else
            {
                return new QueryGroup(new QueryField(field.Name, what));
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="what"></param>
        /// <returns></returns>
        internal static QueryGroup WhatToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] T>(T what)
        {
            if (what == null)
            {
                return null;
            }
            else if (what is QueryField field)
            {
                return ToQueryGroup(field);
            }
            else if (what is IEnumerable<QueryField> fields)
            {
                return ToQueryGroup(fields);
            }
            else if (what is QueryGroup group)
            {
                return group;
            }
            else
            {
                var type = TypeCache.Get(typeof(T)).GetUnderlyingType();
                if (TypeCache.Get(type).IsAnonymousType() || type == StaticType.Object)
                {
                    return QueryGroup.Parse(what, throwException: false);
                }
            }
            return null;
        }

        #endregion

        #region ToQueryGroup

        /// <summary>
        ///
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup(object obj)
        {
            if (obj == null)
            {
                return null;
            }
            if (obj is QueryGroup queryGroup)
            {
                return queryGroup;
            }
            var type = obj.GetType();
            if (TypeCache.Get(type).IsClassType())
            {
                return QueryGroup.Parse(obj, throwException: true);
            }
            else
            {
                throw new Exceptions.InvalidExpressionException("Only dynamic object is supported in the 'where' expression.");
            }
        }

        /// <summary>
        /// Expands the key-based <paramref name="where"/> to all the columns of a composite primary key (if the table has one).
        /// </summary>
        /// <param name="where">The where created from the single primary/identity key.</param>
        /// <param name="entity">The entity (or dictionary) that holds the key values.</param>
        /// <param name="dbFields">The fields of the table.</param>
        /// <returns></returns>
        internal static QueryGroup ExpandToCompositePrimaryKey(QueryGroup where,
            object entity,
            DbFieldCollection dbFields)
        {
            var primaryDbFields = dbFields?.GetItems().Where(dbField => dbField.IsPrimary).AsList();
            if (where == null || entity == null || primaryDbFields == null || primaryDbFields.Count <= 1)
            {
                return where;
            }
            var queryFields = new List<QueryField>();
            foreach (var primaryDbField in primaryDbFields)
            {
                var field = new Field(primaryDbField.Name);
                queryFields.AddRange(entity is IDictionary<string, object> dictionary ?
                    ToQueryGroup(field, dictionary).GetFields(true) :
                    ToQueryGroup(primaryDbField, entity).GetFields(true));
            }
            return new QueryGroup(queryFields);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="dbField"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup(DbField dbField,
            object entity)
        {
            if (entity == null)
            {
                return null;
            }
            if (dbField != null)
            {
                var type = entity.GetRuntimeType();
                if (TypeCache.Get(type).IsClassType())
                {
                    var properties = PropertyCache.Get(type) ?? type.GetClassProperties();
                    var property = properties?
                        .FirstOrDefault(p => string.Equals(p.GetMappedName(), dbField.Name, StringComparison.OrdinalIgnoreCase));
                    if (property != null)
                    {
                        return new QueryGroup(property.PropertyInfo.AsQueryField(entity));
                    }
                }
                else
                {
                    return new QueryGroup(new QueryField(dbField.Name, entity));
                }
            }
            throw new KeyFieldNotFoundException($"No primary key and identity key found.");
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="where"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(Expression<Func<TEntity, bool>> where)
            where TEntity : class
        {
            if (where == null)
            {
                return null;
            }
            return QueryGroup.Parse<TEntity>(where);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="field"></param>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup(Field field,
            IDictionary<string, object> dictionary)
        {
            if (!dictionary.ContainsKey(field.Name))
            {
                throw new MissingFieldsException(new[] { field.Name });
            }
            return ToQueryGroup(new QueryField(field.Name, dictionary[field.Name]));
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="field"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(Field field,
            TEntity entity)
            where TEntity : class
        {
            var type = GetEntityType<TEntity>(entity);
            return TypeCache.Get(type).IsDictionaryStringObject() ? ToQueryGroup(field, (IDictionary<string, object>)entity) :
                ToQueryGroup(PropertyCache.Get<TEntity>(field, includeMappings: true) ?? PropertyCache.Get(type, field, includeMappings: true), entity);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="property"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(ClassProperty property,
            TEntity entity)
            where TEntity : class
        {
            return ToQueryGroup(property.PropertyInfo.AsQueryField(entity));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="queryField"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup(QueryField queryField)
        {
            if (queryField == null)
            {
                return null;
            }
            return new QueryGroup(queryField);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="queryFields"></param>
        /// <returns></returns>
        internal static QueryGroup ToQueryGroup(IEnumerable<QueryField> queryFields)
        {
            if (queryFields == null)
            {
                return null;
            }
            return new QueryGroup(queryFields);
        }

        #endregion

        /// <summary>
        ///
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        internal static Field GetPrimaryOrIdentityKey([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType)
        {
            return entityType != null ? (PrimaryCache.Get(entityType) ?? IdentityCache.Get(entityType))?.AsField() : null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entities"></param>
        internal static void ThrowIfNullOrEmpty<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            if (entities == null)
            {
                throw new ArgumentNullException(nameof(entities), "The entities must not be null.");
            }
            if (!entities.Any())
            {
                throw new EmptyException("The entities must not be empty.");
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        internal static void ValidateTransactionConnectionObject(this IDbConnection connection,
            IDbTransaction transaction)
        {
            if (transaction != null && transaction.Connection != connection)
            {
                throw new InvalidOperationException("The transaction connection object is different from the current connection object.");
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="where"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        internal static void WhereToCommandParameters(DbCommand command,
            QueryGroup where,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields)
        {
            DbCommandExtension.CreateParameters(command, where, propertiesToSkip: null, entityType, dbFields);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="properties"></param>
        /// <param name="qualifiers"></param>
        /// <returns></returns>
        internal static QueryGroup CreateQueryGroupForUpsert(object entity,
            IEnumerable<ClassProperty> properties,
            IEnumerable<Field> qualifiers = null)
        {
            var queryFields = new List<QueryField>();
            foreach (var field in qualifiers)
            {
                var property = properties?.FirstOrDefault(
                    p => string.Equals(p.GetMappedName(), field.Name, StringComparison.OrdinalIgnoreCase));

                if (property != null)
                {
                    queryFields.Add(new QueryField(field.Name, property.PropertyInfo.GetValue(entity)));
                }
            }
            return new QueryGroup(queryFields);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="qualifiers"></param>
        /// <returns></returns>
        internal static QueryGroup CreateQueryGroupForUpsert(IDictionary<string, object> dictionary,
            IEnumerable<Field> qualifiers = null)
        {
            if (qualifiers?.Any() != true)
            {
                throw new MissingFieldsException();
            }

            var queryFields = new List<QueryField>();

            foreach (var field in qualifiers)
            {
                if (dictionary.ContainsKey(field.Name))
                {
                    queryFields.Add(new QueryField(field.Name, dictionary[field.Name]));
                }
            }

            if (!queryFields.Any())
            {
                throw new MissingFieldsException();
            }

            return new QueryGroup(queryFields);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="entities"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        internal static IEnumerable<TResult> ExtractPropertyValues<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity, TResult>(IEnumerable<TEntity> entities,
            ClassProperty property)
            where TEntity : class
        {
            return ClassExpression.GetEntitiesPropertyValues<TEntity, TResult>(entities, property);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static IEnumerable<Field> GetQualifiedFields<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(TEntity entity)
            where TEntity : class
        {
            var typeOfEntity = GetEntityType<TEntity>(entity);
            return !TypeCache.Get(typeOfEntity).IsClassType() ? Field.ParseObject(entity) : FieldCache.Get(typeOfEntity);
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="fields"></param>
        /// <returns></returns>
        internal static IEnumerable<Field> GetQualifiedFields<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(IEnumerable<Field> fields)
            where TEntity : class
        {
            return (fields ?? (!TypeCache.Get(typeof(TEntity)).IsDictionaryStringObject() ? FieldCache.Get<TEntity>() : null)).AsList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="fields"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static IEnumerable<Field> GetQualifiedFields<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(IEnumerable<Field> fields,
            TEntity entity)
            where TEntity : class
        {
            return (fields ?? GetQualifiedFields(entity)).AsList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="parameterName"></param>
        /// <param name="values"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string ToRawSqlWithArrayParams(string commandText,
            string parameterName,
            IEnumerable<object> values,
            IDbSetting dbSetting)
        {
            // Check for the defined parameter
            if (commandText.IndexOf(parameterName, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return commandText;
            }

            // Return if there is no values
            if (values?.Any() != true)
            {
                return commandText;
            }

            // Get the variables needed
            var parameters = values.Select((_, index) =>
                string.Concat(parameterName, index.ToString(System.Globalization.CultureInfo.InvariantCulture)).AsParameter(dbSetting));

            // Replace the target parameter
            return commandText.Replace(parameterName.AsParameter(dbSetting), parameters.Join(", "));
        }

        #region CreateDbCommandForExecution

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="transaction"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="traceKey"></param>
        /// <param name="trace"></param>
        /// <returns></returns>
        internal static DbCommand CreateDbCommandForExecution(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType = null,
            DbFieldCollection dbFields = null,
            bool skipCommandArrayParametersCheck = true,
            string traceKey = null,
            ITrace trace = null)
        {
            var preparation = Tracer.CreatePreparationTrace(traceKey, trace, connection, commandText);
            try
            {
                // Validate
                ValidateTransactionConnectionObject(connection, transaction);

                // Open
                connection.EnsureOpen();

                // Call
                return CreateDbCommandForExecutionInternal(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    entityType: entityType,
                    dbFields: dbFields,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
            catch (Exception error)
            {
                Tracer.ReportPreparationFailure(preparation, trace, error);
                throw;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="transaction"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <param name="traceKey"></param>
        /// <param name="trace"></param>
        /// <returns></returns>
        internal static async Task<DbCommand> CreateDbCommandForExecutionAsync(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            CancellationToken cancellationToken = default,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType = null,
            DbFieldCollection dbFields = null,
            bool skipCommandArrayParametersCheck = true,
            string traceKey = null,
            ITrace trace = null)
        {
            var preparation = Tracer.CreatePreparationTrace(traceKey, trace, connection, commandText);
            try
            {
                // Validate
                ValidateTransactionConnectionObject(connection, transaction);

                // Open
                await connection.EnsureOpenAsync(cancellationToken).ConfigureAwait(false);

                // Call
                return CreateDbCommandForExecutionInternal(connection: connection,
                    commandText: commandText,
                    param: param,
                    commandType: commandType,
                    commandTimeout: commandTimeout,
                    transaction: transaction,
                    entityType: entityType,
                    dbFields: dbFields,
                    skipCommandArrayParametersCheck: skipCommandArrayParametersCheck);
            }
            catch (Exception error)
            {
                await Tracer.ReportPreparationFailureAsync(preparation, trace, error).ConfigureAwait(false);
                throw;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="commandType"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="transaction"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <param name="skipCommandArrayParametersCheck"></param>
        /// <returns></returns>
        private static DbCommand CreateDbCommandForExecutionInternal(this IDbConnection connection,
            string commandText,
            object param = null,
            CommandType? commandType = null,
            int? commandTimeout = null,
            IDbTransaction transaction = null,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType = null,
            DbFieldCollection dbFields = null,
            bool skipCommandArrayParametersCheck = true)
        {
            // Command
            var command = connection
                .CreateCommand(commandText, commandType, commandTimeout, transaction);

            // Func
            if (param != null)
            {
                var func = FunctionCache.GetPlainTypeToDbParametersCompiledFunction(param.GetRuntimeType(), entityType, dbFields);
                if (func != null)
                {
                    var cmd = (DbCommand)command;
                    func(cmd, param);
                    return cmd;
                }
            }

            // ArrayParameters
            var commandArrayParametersText = (CommandArrayParametersText)null;
            if (param != null && !skipCommandArrayParametersCheck)
            {
                commandArrayParametersText = GetCommandArrayParametersText(commandText,
                   param,
                   DbSettingMapper.Get(connection));
            }

            // Check
            if (commandArrayParametersText != null)
            {
                // CommandText
                command.CommandText = commandArrayParametersText.CommandText;

                // Array parameters
                command.CreateParametersFromArray(commandArrayParametersText);
            }

            // Normal parameters
            if (param != null)
            {
                var propertiesToSkip = commandArrayParametersText?.CommandArrayParameters?
                    .Select(cap => cap.ParameterName)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                command.CreateParameters(param, propertiesToSkip, entityType, dbFields);
            }

            // Return the command
            return (DbCommand)command;
        }

        #endregion

        #region GetCommandArrayParameters

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static CommandArrayParametersText GetCommandArrayParametersText(string commandText,
            object param,
            IDbSetting dbSetting)
        {
            if (param == null)
            {
                return null;
            }

            // ExpandoObject
            if (param is IDictionary<string, object> objects)
            {
                return GetCommandArrayParametersText(commandText, objects, dbSetting);
            }

            // QueryField
            else if (param is QueryField field)
            {
                return GetCommandArrayParametersText(commandText, field, dbSetting);
            }

            // QueryFields
            else if (param is IEnumerable<QueryField> fields)
            {
                return GetCommandArrayParametersText(commandText, fields, dbSetting);
            }

            // QueryGroup
            else if (param is QueryGroup group)
            {
                return GetCommandArrayParametersText(commandText, group, dbSetting);
            }

            // Others
            else
            {
                return GetCommandArrayParametersTextInternal(commandText, param, dbSetting);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="param"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static CommandArrayParametersText GetCommandArrayParametersTextInternal(string commandText,
            object param,
            IDbSetting dbSetting)
        {
            if (param == null)
            {
                return null;
            }

            // Variables
            var commandArrayParametersText = (CommandArrayParametersText)null;

            // CommandArrayParameters
            foreach (var property in TypeCache.GetProperties(param.GetRuntimeType()))
            {
                var propertyHandler = PropertyHandlerCache.Get<object>(property.DeclaringType, property);
                if (propertyHandler != null ||
                    property.PropertyType == StaticType.String ||
!StaticType.IEnumerable.IsAssignableFrom(property.PropertyType))
                {
                    continue;
                }

                // Get
                var commandArrayParameter = GetCommandArrayParameter(
                    property.Name,
                    property.GetValue(param));

                // Skip
                if (commandArrayParameter == null)
                {
                    continue;
                }

                // Create
                if (commandArrayParametersText == null)
                {
                    commandArrayParametersText = new CommandArrayParametersText();
                }

                // CommandText
                commandText = GetRawSqlText(commandText,
                    property.Name,
                    commandArrayParameter.Values,
                    dbSetting);

                // Add
                commandArrayParametersText.CommandArrayParameters.Add(commandArrayParameter);
            }

            // CommandText
            if (commandArrayParametersText != null)
            {
                commandArrayParametersText.CommandText = commandText;
            }

            // Return
            return commandArrayParametersText;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="dictionary"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static CommandArrayParametersText GetCommandArrayParametersText(string commandText,
            IDictionary<string, object> dictionary,
            IDbSetting dbSetting)
        {
            if (dictionary == null)
            {
                return null;
            }

            // Variables
            var commandArrayParametersText = (CommandArrayParametersText)null;

            // CommandArrayParameters
            foreach (var kvp in dictionary)
            {
                // Get
                var commandArrayParameter = GetCommandArrayParameter(
                    kvp.Key,
                    kvp.Value);

                // Skip
                if (commandArrayParameter == null)
                {
                    continue;
                }

                // Create
                if (commandArrayParametersText == null)
                {
                    commandArrayParametersText = new CommandArrayParametersText();
                }

                // CommandText
                commandText = GetRawSqlText(commandText,
                    kvp.Key,
                    commandArrayParameter.Values,
                    dbSetting);

                // Add
                commandArrayParametersText.CommandArrayParameters.Add(commandArrayParameter);
            }

            // CommandText
            if (commandArrayParametersText != null)
            {
                commandArrayParametersText.CommandText = commandText;
            }

            // Return
            return commandArrayParametersText;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="queryField"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static CommandArrayParametersText GetCommandArrayParametersText(string commandText,
            QueryField queryField,
            IDbSetting dbSetting)
        {
            if (queryField == null)
            {
                return null;
            }

            // Skip
            if (IsPreConstructed(commandText, queryField))
            {
                return null;
            }

            // Get
            var commandArrayParameter = GetCommandArrayParameter(
                queryField.Field.Name,
                queryField.Parameter.Value);

            // Check
            if (commandArrayParameter == null)
            {
                return null;
            }

            // Create
            var commandArrayParametersText = new CommandArrayParametersText
            {
                CommandText = GetRawSqlText(commandText,
                    queryField.Field.Name,
                    commandArrayParameter.Values,
                    dbSetting),
                DbType = queryField.Parameter.DbType
            };

            // CommandArrayParameters
            commandArrayParametersText.CommandArrayParameters.Add(commandArrayParameter);

            // Return
            return commandArrayParametersText;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="queryFields"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static CommandArrayParametersText GetCommandArrayParametersText(string commandText,
            IEnumerable<QueryField> queryFields,
            IDbSetting dbSetting)
        {
            if (queryFields == null)
            {
                return null;
            }

            // Variables
            var commandArrayParametersText = (CommandArrayParametersText)null;

            // CommandArrayParameters
            foreach (var queryField in queryFields)
            {
                // Skip
                if (IsPreConstructed(commandText, queryField))
                {
                    continue;
                }

                // Get
                var commandArrayParameter = GetCommandArrayParameter(
                    queryField.Field.Name,
                    queryField.Parameter.Value);

                // Skip
                if (commandArrayParameter == null)
                {
                    continue;
                }

                // Create
                if (commandArrayParametersText == null)
                {
                    commandArrayParametersText = new CommandArrayParametersText()
                    {
                        DbType = queryField.Parameter.DbType
                    };
                }

                // CommandText
                commandText = GetRawSqlText(commandText,
                    queryField.Field.Name,
                    commandArrayParameter.Values,
                    dbSetting);

                // Add
                commandArrayParametersText.CommandArrayParameters.Add(commandArrayParameter);
            }

            // CommandText
            if (commandArrayParametersText != null)
            {
                commandArrayParametersText.CommandText = commandText;
            }

            // Return
            return commandArrayParametersText;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="queryGroup"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static CommandArrayParametersText GetCommandArrayParametersText(string commandText,
            QueryGroup queryGroup,
            IDbSetting dbSetting)
        {
            return GetCommandArrayParametersText(commandText, queryGroup.GetFields(traverse: true), dbSetting);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="parameterName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static CommandArrayParameter GetCommandArrayParameter(string parameterName,
            object value)
        {
            var valueType = value?.GetType();
            var propertyHandler = valueType != null ? PropertyHandlerCache.Get<object>(valueType) : null;

            if (value == null ||
                propertyHandler != null ||
                value is string ||
!(value is IEnumerable values))
            {
                return null;
            }

            // Return
            return new CommandArrayParameter(parameterName, values.WithType<object>());
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="parameterName"></param>
        /// <param name="values"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string GetRawSqlText(string commandText,
            string parameterName,
            IEnumerable values,
            IDbSetting dbSetting)
        {
            if (commandText.IndexOf(parameterName, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return commandText;
            }

            // Items
            var items = values.WithType<object>();
            if (!items.Any())
            {
                var parameter = parameterName.AsParameter(dbSetting);
                return commandText.Replace(parameter, string.Concat("(SELECT ", parameter, " WHERE 1 = 0)"));
            }

            // Get the variables needed
            var parameters = items.Select((_, index) =>
                string.Concat(parameterName, index.ToString(System.Globalization.CultureInfo.InvariantCulture)).AsParameter(dbSetting));

            // Replace the target parameter
            return commandText.Replace(parameterName.AsParameter(dbSetting), parameters.Join(", "));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="queryField"></param>
        /// <returns></returns>
        private static bool IsPreConstructed(string commandText,
            QueryField queryField)
        {
            // Check the IN operation parameters
            if (queryField.Operation == Operation.In || queryField.Operation == Operation.NotIn)
            {
                if (commandText.IndexOf(string.Concat(queryField.Parameter.Name, "_In_"), StringComparison.OrdinalIgnoreCase) > 0)
                {
                    return true;
                }
            }

            // Check the BETWEEN operation parameters
            else if (queryField.Operation == Operation.Between || queryField.Operation == Operation.NotBetween)
            {
                if (commandText.IndexOf(string.Concat(queryField.Parameter.Name, "_Left"), StringComparison.OrdinalIgnoreCase) > 0)
                {
                    return true;
                }
            }

            // Return
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entities"></param>
        /// <returns></returns>
        internal static string GetMappedName<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            return GetMappedName<TEntity>(entities?.FirstOrDefault());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        internal static string GetMappedName<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(TEntity entity)
            where TEntity : class
        {
            return ClassMappedNameCache.Get(GetEntityType<TEntity>(entity));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entities"></param>
        /// <returns></returns>
        [return: DynamicallyAccessedMembers(Trimming.Entity)]
        internal static Type GetEntityType<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            return GetEntityType<TEntity>(entities?.FirstOrDefault());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        [return: DynamicallyAccessedMembers(Trimming.Entity)]
        internal static Type GetEntityType<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(TEntity entity)
            where TEntity : class
        {
            return TypeExtension.GetRuntimeType<TEntity>(entity);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private static object GetEntityFieldValue(object entity,
            string fieldName)
        {
            if (entity == null || fieldName == null)
            {
                return null;
            }
            if (entity is IDictionary<string, object> dictionary)
            {
                return dictionary.TryGetValue(fieldName, out var value) ? value : null;
            }
            return TypeCache.GetProperties(entity.GetRuntimeType())
                .FirstOrDefault(property => string.Equals(property.Name, fieldName, StringComparison.OrdinalIgnoreCase))
                ?.GetValue(entity);
        }

        #endregion
    }
}
