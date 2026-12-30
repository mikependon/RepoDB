#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Diagnostics.CodeAnalysis;
using RepoDb.Enumerations;
using RepoDb.Extensions;
using RepoDb.Interfaces;
using RepoDb.Reflection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Linq;

namespace RepoDb
{
    /// <summary>
    /// A class that is being used to cache the compiled functions.
    /// </summary>
    internal static class FunctionCache
    {
        #region Helpers

        /// <summary>
        /// Generates a key from the names and the types of the fields of the reader, in the order of their ordinals.
        /// </summary>
        /// <param name="reader">The instance of <see cref="DbDataReader"/> object.</param>
        /// <returns>The generated key.</returns>
        private static SequenceKey<(string, Type)> GetReaderFieldsKey(DbDataReader reader)
        {
            if (reader is null)
            {
                return new SequenceKey<(string, Type)>(null);
            }

            var fields = new (string, Type)[reader.FieldCount];
            for (var ordinal = 0; ordinal < fields.Length; ordinal++)
            {
                fields[ordinal] = (reader.GetName(ordinal), reader.GetFieldType(ordinal));
            }

            return new SequenceKey<(string, Type)>(fields);
        }

        #endregion

        #region GetDataReaderToDataEntityCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="reader"></param>
        /// <param name="dbFields">The list of the <see cref="DbField"/> objects to be used.</param>
        /// <param name="dbSetting">The instance of <see cref="IDbSetting"/> object to be used.</param>
        /// <returns></returns>
        internal static Func<DbDataReader, TResult> GetDataReaderToTypeCompiledFunction<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>(DbDataReader reader,
            DbFieldCollection dbFields = null,
            IDbSetting dbSetting = null)
        {
            return DataReaderToTypeCache<TResult>.Get(reader, dbFields, dbSetting);
        }

        #region DataReaderToTypeCache

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        private static class DataReaderToTypeCache<[DynamicallyAccessedMembers(Trimming.Entity)] TResult>
        {
            private static ConcurrentDictionary<(SequenceKey<(string, Type)>, ConversionType), Func<DbDataReader, TResult>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="reader"></param>
            /// <param name="dbFields">The list of the <see cref="DbField"/> objects to be used.</param>
            /// <param name="dbSetting">The instance of <see cref="IDbSetting"/> object to be used.</param>
            /// <returns></returns>
            internal static Func<DbDataReader, TResult> Get(DbDataReader reader,
                DbFieldCollection dbFields = null,
                IDbSetting dbSetting = null)
            {
                var key = GetKey(reader);
                return cache.GetOrAdd(key, valueFactory: l => FunctionFactory.CompileDataReaderToType<TResult>(reader, dbFields, dbSetting));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="reader"></param>
            /// <returns></returns>
            private static (SequenceKey<(string, Type)>, ConversionType) GetKey(DbDataReader reader)
            {
                return (GetReaderFieldsKey(reader), GlobalConfiguration.Options.ConversionType);
            }
        }

        #endregion

        #endregion

        #region GetDataReaderToExpandoObjectCompileFunction

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="dbFields"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static Func<DbDataReader, dynamic> GetDataReaderToExpandoObjectCompileFunction(DbDataReader reader,
            DbFieldCollection dbFields = null,
            IDbSetting dbSetting = null)
        {
            return DataReaderToExpandoObjectCache.Get(reader, dbFields, dbSetting);
        }

        #region DataReaderToExpandoObjectCache

        /// <summary>
        /// 
        /// </summary>
        private static class DataReaderToExpandoObjectCache
        {
            private static ConcurrentDictionary<(SequenceKey<(string, Type)>, ConversionType), Func<DbDataReader, dynamic>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="reader"></param>
            /// <param name="dbFields"></param>
            /// <param name="dbSetting"></param>
            /// <returns></returns>
            internal static Func<DbDataReader, dynamic> Get(DbDataReader reader,
                DbFieldCollection dbFields = null,
                IDbSetting dbSetting = null)
            {
                var key = GetKey(reader);
                if (!cache.TryGetValue(key, out var result))
                {
                    result = FunctionFactory.CompileDataReaderToExpandoObject(reader, dbFields, dbSetting);
                    cache.TryAdd(key, result);
                }
                return result;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="reader"></param>
            /// <returns></returns>
            private static (SequenceKey<(string, Type)>, ConversionType) GetKey(DbDataReader reader)
            {
                return (GetReaderFieldsKey(reader), GlobalConfiguration.Options.ConversionType);
            }
        }

        #endregion

        #endregion

        #region GetDataEntityDbParameterSetterCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="inputFields"></param>
        /// <param name="outputFields"></param>
        /// <param name="dbSetting"></param>
        /// <param name="dbHelper"></param>
        /// <returns></returns>
        internal static Action<DbCommand, object> GetDataEntityDbParameterSetterCompiledFunction([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            string cacheKey,
            IEnumerable<DbField> inputFields,
            IEnumerable<DbField> outputFields,
            IDbSetting dbSetting = null,
            IDbHelper dbHelper = null)
        {
            return DataEntityDbParameterSetterCache.Get(entityType,
                cacheKey,
                inputFields,
                outputFields,
                dbSetting,
                dbHelper);
        }

        #region DataEntityDbParameterSetterCache

        /// <summary>
        /// 
        /// </summary>
        private static class DataEntityDbParameterSetterCache
        {
            private static ConcurrentDictionary<(Type, string, SequenceKey<DbField>, SequenceKey<DbField>, ConversionType), Action<DbCommand, object>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityType"></param>
            /// <param name="cacheKey"></param>
            /// <param name="inputFields"></param>
            /// <param name="outputFields"></param>
            /// <param name="dbSetting"></param>
            /// <param name="dbHelper"></param>
            /// <returns></returns>
            internal static Action<DbCommand, object> Get([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
                string cacheKey,
                IEnumerable<DbField> inputFields,
                IEnumerable<DbField> outputFields,
                IDbSetting dbSetting = null,
                IDbHelper dbHelper = null)
            {
                var key = GetKey(entityType, cacheKey, inputFields, outputFields);
                if (!cache.TryGetValue(key, out var func))
                {
                    if (TypeCache.Get(entityType).IsDictionaryStringObject())
                    {
                        func = FunctionFactory.CompileDictionaryStringObjectDbParameterSetter(entityType, inputFields, dbSetting, dbHelper);
                    }
                    else
                    {
                        func = FunctionFactory.CompileDataEntityDbParameterSetter(entityType, inputFields, outputFields, dbSetting, dbHelper);
                    }
                }
                return func;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityType"></param>
            /// <param name="cacheKey"></param>
            /// <param name="inputFields"></param>
            /// <param name="outputFields"></param>
            /// <returns></returns>
            private static (Type, string, SequenceKey<DbField>, SequenceKey<DbField>, ConversionType) GetKey(Type entityType,
                string cacheKey,
                IEnumerable<DbField> inputFields,
                IEnumerable<DbField> outputFields)
            {
                return (entityType,
                    cacheKey,
                    new SequenceKey<DbField>(inputFields),
                    new SequenceKey<DbField>(outputFields),
                    GlobalConfiguration.Options.ConversionType);
            }
        }

        #endregion

        #endregion

        #region GetDataEntityListDbParameterSetterCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="cacheKey"></param>
        /// <param name="inputFields"></param>
        /// <param name="outputFields"></param>
        /// <param name="batchSize"></param>
        /// <param name="dbSetting"></param>
        /// <param name="dbHelper"></param>
        /// <returns></returns>
        internal static Action<DbCommand, IList<object>> GetDataEntityListDbParameterSetterCompiledFunction([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            string cacheKey,
            IEnumerable<DbField> inputFields,
            IEnumerable<DbField> outputFields,
            int batchSize,
            IDbSetting dbSetting = null,
            IDbHelper dbHelper = null)
        {
            return DataEntityListDbParameterSetterCache.Get(entityType, cacheKey, inputFields, outputFields, batchSize, dbSetting, dbHelper);
        }

        #region DataEntityListDbParameterSetterCache

        /// <summary>
        /// 
        /// </summary>
        private static class DataEntityListDbParameterSetterCache
        {
            private static ConcurrentDictionary<(Type, int, string, SequenceKey<DbField>, SequenceKey<DbField>, ConversionType), Action<DbCommand, IList<object>>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityType"></param>
            /// <param name="cacheKey"></param>
            /// <param name="inputFields"></param>
            /// <param name="outputFields"></param>
            /// <param name="batchSize"></param>
            /// <param name="dbSetting"></param>
            /// <param name="dbHelper"></param>
            /// <returns></returns>
            internal static Action<DbCommand, IList<object>> Get([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
                string cacheKey,
                IEnumerable<DbField> inputFields,
                IEnumerable<DbField> outputFields,
                int batchSize,
                IDbSetting dbSetting = null,
                IDbHelper dbHelper = null)
            {
                var key = GetKey(entityType, cacheKey, inputFields, outputFields, batchSize);
                if (!cache.TryGetValue(key, out var func))
                {
                    if (TypeCache.Get(entityType).IsDictionaryStringObject())
                    {
                        func = FunctionFactory.CompileDictionaryStringObjectListDbParameterSetter(entityType,
                            inputFields,
                            batchSize,
                            dbSetting,
                            dbHelper);
                    }
                    else
                    {
                        func = FunctionFactory.CompileDataEntityListDbParameterSetter(entityType,
                            inputFields,
                            outputFields,
                            batchSize,
                            dbSetting,
                            dbHelper);
                    }
                    cache.TryAdd(key, func);
                }
                return func;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entityType"></param>
            /// <param name="cacheKey"></param>
            /// <param name="inputFields"></param>
            /// <param name="outputFields"></param>
            /// <param name="batchSize"></param>
            /// <returns></returns>
            private static (Type, int, string, SequenceKey<DbField>, SequenceKey<DbField>, ConversionType) GetKey(Type entityType,
                string cacheKey,
                IEnumerable<DbField> inputFields,
                IEnumerable<DbField> outputFields,
                int batchSize)
            {
                return (entityType,
                    batchSize,
                    cacheKey,
                    new SequenceKey<DbField>(inputFields),
                    new SequenceKey<DbField>(outputFields),
                    GlobalConfiguration.Options.ConversionType);
            }
        }

        #endregion

        #endregion

        #region GetDbCommandToPropertyCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="field"></param>
        /// <param name="parameterName"></param>
        /// <param name="index"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static Action<TEntity, DbCommand> GetDbCommandToPropertyCompiledFunction<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>(Field field,
            string parameterName,
            int index,
            IDbSetting dbSetting = null)
            where TEntity : class
        {
            return DbCommandToPropertyCache<TEntity>.Get(field, parameterName, index, dbSetting);
        }

        #region DbCommandToPropertyCache

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        private static class DbCommandToPropertyCache<[DynamicallyAccessedMembers(Trimming.Entity)] TEntity>
            where TEntity : class
        {
            private static ConcurrentDictionary<(Field, string, int, ConversionType), Action<TEntity, DbCommand>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="field"></param>
            /// <param name="parameterName"></param>
            /// <param name="index"></param>
            /// <param name="dbSetting"></param>
            /// <returns></returns>
            internal static Action<TEntity, DbCommand> Get(Field field,
                string parameterName,
                int index,
                IDbSetting dbSetting = null)
            {
                var key = (field, parameterName, index, GlobalConfiguration.Options.ConversionType);
                if (!cache.TryGetValue(key, out var func))
                {
                    func = FunctionFactory.CompileDbCommandToProperty<TEntity>(field, parameterName, index, dbSetting);
                    cache.TryAdd(key, func);
                }
                return func;
            }
        }

        #endregion

        #endregion

        #region GetDataEntityPropertySetterCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        internal static Action<object, object> GetDataEntityPropertySetterCompiledFunction([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            Field field)
        {
            return DataEntityPropertySetterCache.Get(entityType, field);
        }

        #region DataEntityPropertySetterCache

        /// <summary>
        /// 
        /// </summary>
        private static class DataEntityPropertySetterCache
        {
            private static ConcurrentDictionary<(Type, Field, ConversionType), Action<object, object>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="type"></param>
            /// <param name="field"></param>
            /// <returns></returns>
            internal static Action<object, object> Get([DynamicallyAccessedMembers(Trimming.Entity)] Type type,
                Field field)
            {
                var key = (type, field, GlobalConfiguration.Options.ConversionType);
                if (!cache.TryGetValue(key, out var func))
                {
                    if (TypeCache.Get(type).IsDictionaryStringObject())
                    {
                        func = FunctionFactory.CompileDictionaryStringObjectItemSetter(type, field);
                    }
                    else
                    {
                        func = FunctionFactory.CompileDataEntityPropertySetter(type, field);
                    }
                    cache.TryAdd(key, func);
                }
                return func;
            }
        }

        #endregion

        #endregion

        #region GetPlainTypeToDbParametersCompiledFunction

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramType"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        internal static Action<DbCommand, object> GetPlainTypeToDbParametersCompiledFunction([DynamicallyAccessedMembers(Trimming.Entity)] Type paramType,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            return PlainTypeToDbParametersCompiledFunctionCache.Get(paramType, entityType, dbFields);
        }

        #region PlainTypeToDbParametersCompiledFunctionCache

        /// <summary>
        /// 
        /// </summary>
        private static class PlainTypeToDbParametersCompiledFunctionCache
        {
            private static ConcurrentDictionary<(Type, Type, ConversionType), Action<DbCommand, object>> cache = new();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="paramType"></param>
            /// <param name="entityType"></param>
            /// <param name="dbFields"></param>
            /// <returns></returns>
            internal static Action<DbCommand, object> Get([DynamicallyAccessedMembers(Trimming.Entity)] Type paramType,
                [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
                DbFieldCollection dbFields = null)
            {
                if (paramType == null)
                {
                    return null;
                }
                var key = (paramType, entityType, GlobalConfiguration.Options.ConversionType);
                if (!cache.TryGetValue(key, out var func))
                {
                    if (paramType.IsPlainType())
                    {
                        func = FunctionFactory.GetPlainTypeToDbParametersCompiledFunction(paramType, entityType, dbFields);
                    }
                    cache.TryAdd(key, func);
                }
                return func;
            }
        }

        #endregion

        #endregion
    }
}
