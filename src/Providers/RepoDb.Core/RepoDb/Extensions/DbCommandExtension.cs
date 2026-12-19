#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Diagnostics.CodeAnalysis;
using RepoDb.Attributes.Parameter;
using RepoDb.Enumerations;
using RepoDb.Exceptions;
using RepoDb.Extensions.QueryFields;
using RepoDb.Helpers;
using RepoDb.Interfaces;
using RepoDb.Options;
using RepoDb.Resolvers;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace RepoDb.Extensions
{
    /// <summary>
    /// Contains the extension methods for <see cref="IDbCommand"/> object.
    /// </summary>
    public static class DbCommandExtension
    {
        #region Privates

        private static ClientTypeToDbTypeResolver clientTypeToDbTypeResolver = new();
        private static DbTypeToClientTypeResolver dbTypeToClientTypeResolver = new();

        #endregion

        #region CreateParameter

        /// <summary>
        /// Creates a parameter for a command object.
        /// </summary>
        /// <param name="command">The command object instance to be used.</param>
        /// <param name="name">The name of the parameter.</param>
        /// <param name="value">The value of the parameter.</param>
        /// <param name="dbType">The database type of the parameter.</param>
        /// <returns>An instance of the newly created parameter object.</returns>
        public static IDbDataParameter CreateParameter(this IDbCommand command,
            string name,
            object value,
            DbType? dbType)
        {
            return CreateParameter(command, name, value, dbType, parameterDirection: null);
        }

        /// <summary>
        /// Creates a parameter for a command object.
        /// </summary>
        /// <param name="command">The command object instance to be used.</param>
        /// <param name="name">The name of the parameter.</param>
        /// <param name="value">The value of the parameter.</param>
        /// <param name="dbType">The database type of the parameter.</param>
        /// <param name="parameterDirection">The direction of the parameter.</param>
        /// <returns>An instance of the newly created parameter object.</returns>
        public static IDbDataParameter CreateParameter(this IDbCommand command,
            string name,
            object value,
            DbType? dbType,
            ParameterDirection? parameterDirection)
        {
            // Create the parameter
            var parameter = command.CreateParameter();
            var dbSetting = DbSettingMapper.Get(command.Connection);
            var isJson = DbJsonParameterHelper.TryConvert(value, out value);

            // Set the values
            parameter.ParameterName = name.AsParameterName(dbSetting);

            // Set DbType if needed. Some providers require the DbType to be set before the value is set, otherwise it will throw an exception.
            if (dbSetting?.RequiresDbTypeBeforeValue == true)
            {
                parameter.DbType = dbType ?? (value != null ? clientTypeToDbTypeResolver.Resolve(value.GetType()) : null) ?? parameter.DbType;
            }

            parameter.Value = value ?? DBNull.Value;

            // The DB Type is auto set when setting the values
            if (dbType != null)
            {
                // Prepare() requires an explicit assignment, weird Microsoft
                parameter.DbType = dbType.Value;
            }

            // JSON
            if (isJson)
            {
                DbJsonParameterHelper.Configure(parameter, dbSetting);
            }

            // Set the direction
            if (parameterDirection != null)
            {
                parameter.Direction = parameterDirection.Value;
            }

            // Table-Valued Parameter
            EnsureTableValueParameter(parameter);

            // Invoke backdoor even via dynamic handler
            if (command.Connection != null)
            {
                DbHelperMapper.Get(command.Connection)?.DynamicHandler(parameter, "RepoDb.Internal.Compiler.Events[AfterCreateDbParameter]");
            }

            // Return the parameter
            return parameter;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="parameter"></param>
        [UnconditionalSuppressMessage("Trimming", "IL2075:'this' argument does not satisfy 'DynamicallyAccessedMembersAttribute' in call to target method.",
            Justification = "Only the SQL Server parameters support the table-valued parameters ('TypeName' property). The SQL Server provider also sets " +
                "the 'TypeName' property statically (see SqlServerDbHelper.DynamicHandler), so that it is not dependent on the reflection when trimmed.")]
        private static void EnsureTableValueParameter(IDbDataParameter parameter)
        {
            if (parameter == null || !(parameter.Value is DataTable table))
            {
                return;
            }

            var property = parameter.GetType().GetProperty("TypeName");
            if (property == null)
            {
                return;
            }

            property.SetValue(parameter, table.TableName);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="commandArrayParametersText"></param>
        internal static void CreateParametersFromArray(this IDbCommand command,
            CommandArrayParametersText commandArrayParametersText)
        {
            if (commandArrayParametersText?.CommandArrayParameters?.Any() != true)
            {
                return;
            }
            var dbSetting = command.Connection.GetDbSetting();
            foreach (var commandArrayParameter in commandArrayParametersText?.CommandArrayParameters)
            {
                CreateParametersFromArray(command,
                    commandArrayParameter,
                    commandArrayParametersText.DbType, dbSetting);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="commandArrayParameter"></param>
        /// <param name="dbType"></param>
        /// <param name="dbSetting"></param>
        private static void CreateParametersFromArray(this IDbCommand command,
            CommandArrayParameter commandArrayParameter,
            DbType? dbType,
            IDbSetting dbSetting)
        {
            var values = commandArrayParameter.Values.AsArray();

            if (values.Length == 0)
            {
                command.Parameters.Add(
                    command.CreateParameter(
                        commandArrayParameter.ParameterName.AsParameterName(dbSetting), value: null, dbType));
            }
            else
            {
                for (var i = 0; i < values.Length; i++)
                {
                    var name = string.Concat(commandArrayParameter.ParameterName, i.ToString(System.Globalization.CultureInfo.InvariantCulture)).AsParameterName(dbSetting);
                    var value = values[i];
                    dbType ??= value?.GetType().GetDbType();
                    command.Parameters.Add(
                        command.CreateParameter(name, value, dbType));
                }
            }
        }

        /// <summary>
        /// Creates a parameter from object by mapping the property from the target entity type.
        /// </summary>
        /// <param name="command">The command object to be used.</param>
        /// <param name="param">The object to be used when creating the parameters.</param>
        [RequiresUnreferencedCode(Trimming.ObjectReflectionMessage)]
        public static void CreateParameters(this IDbCommand command,
            object param)
        {
            CreateParameters(command, param, param?.GetType());
        }

        /// <summary>
        /// Creates a parameter from object by mapping the property from the target entity type.
        /// </summary>
        /// <param name="command">The command object to be used.</param>
        /// <param name="param">The object to be used when creating the parameters.</param>
        /// <param name="entityType">The type of the data entity.</param>
        public static void CreateParameters(this IDbCommand command,
            object param,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType)
        {
            CreateParameters(command, param, propertiesToSkip: null, entityType, dbFields: null);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        internal static void CreateParameters(this IDbCommand command,
            object param,
            HashSet<string> propertiesToSkip,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            // Check
            if (param == null)
            {
                return;
            }

            // IDictionary<string, object>
            if (param is IDictionary<string, object> objects)
            {
                CreateParameters(command, objects, propertiesToSkip, dbFields);
            }

            // QueryField
            else if (param is QueryField field)
            {
                CreateParameters(command, field, propertiesToSkip, entityType, dbFields);
            }

            // IEnumerable<QueryField>
            else if (param is IEnumerable<QueryField> fields)
            {
                CreateParameters(command, fields, propertiesToSkip, entityType, dbFields);
            }

            // QueryGroup
            else if (param is QueryGroup group)
            {
                CreateParameters(command, group, propertiesToSkip, entityType, dbFields);
            }

            // Other
            else
            {
                CreateParametersInternal(command, param, propertiesToSkip, entityType, dbFields);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="size"></param>
        /// <param name="classProperty"></param>
        /// <param name="dbField"></param>
        /// <param name="parameterDirection"></param>
        /// <param name="dbType"></param>
        /// <param name="fallbackType"></param>
        /// <returns></returns>
        private static IDbDataParameter CreateParameter(IDbCommand command,
            string name,
            object value,
            int? size,
            ClassProperty classProperty,
            DbField dbField,
            ParameterDirection? parameterDirection,
            DbType? dbType,
            Type fallbackType)
        {
            var valueType = TypeCache.Get(value?.GetType() ?? classProperty?.PropertyInfo.PropertyType).GetUnderlyingType();

            if (valueType?.IsEnum == true)
            {
                return CreateParameterForEnum(command,
                    valueType,
                    name,
                    value,
                    size,
                    classProperty,
                    dbField,
                    parameterDirection,
                    dbType);
            }
            else
            {
                return CreateParameterForNonEnum(command,
                    valueType,
                    name,
                    value,
                    size,
                    classProperty,
                    dbField,
                    parameterDirection,
                    dbType,
                    fallbackType);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="valueType"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="size"></param>
        /// <param name="classProperty"></param>
        /// <param name="dbField"></param>
        /// <param name="parameterDirection"></param>
        /// <param name="dbType"></param>
        /// <param name="fallbackType"></param>
        /// <returns></returns>
        private static IDbDataParameter CreateParameterForNonEnum(IDbCommand command,
            Type valueType,
            string name,
            object value,
            int? size,
            ClassProperty classProperty,
            DbField dbField,
            ParameterDirection? parameterDirection,
            DbType? dbType,
            Type fallbackType)
        {
            // JSON
            var isJson = DbJsonParameterHelper.TryConvert(value, out value);
            if (isJson)
            {
                valueType = StaticType.String;
            }

            // DbType
            valueType ??= TypeCache.Get(dbField?.Type).GetUnderlyingType() ?? fallbackType;
            dbType ??= classProperty?.GetDbType() ?? (dbField?.Type ?? fallbackType ?? valueType)?.GetDbType();

            // Create the parameter
            var parameter = command.CreateParameter(name, value, dbType, parameterDirection);

            // Property Handler
            InvokePropertyHandler(classProperty, parameter, ref valueType, ref value);

            // Automatic Conversion
            bool converted = AutomaticConvert(dbField, ref valueType, ref value);
            parameter.Value = (value ?? DBNull.Value);
            if (converted)
            {
                parameter.DbType = clientTypeToDbTypeResolver.Resolve(valueType).Value;
            }

            // JSON
            if (isJson)
            {
                DbJsonParameterHelper.Configure(parameter, DbSettingMapper.Get(command.Connection));
            }

            // Set the size
            var parameterSize = GetSize(size, dbField);
            if (parameterSize > 0)
            {
                parameter.Size = parameterSize;
            }

            // Parameter values
            InvokePropertyValueAttributes(parameter, GetPropertyValueAttributes(classProperty, valueType), DbSettingMapper.Get(command.Connection));

            // Return the parameter
            return parameter;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="valueType"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="size"></param>
        /// <param name="classProperty"></param>
        /// <param name="dbField"></param>
        /// <param name="parameterDirection"></param>
        /// <param name="dbType"></param>
        /// <returns></returns>
        private static IDbDataParameter CreateParameterForEnum(IDbCommand command,
            Type valueType,
            string name,
            object value,
            int? size,
            ClassProperty classProperty,
            DbField dbField,
            ParameterDirection? parameterDirection,
            DbType? dbType)
        {
            // DbType
            dbType ??= IsPostgreSqlUserDefined(dbField) ? default :
                classProperty?.GetDbType() ??
                valueType.GetDbType() ??
                (dbField != null ? clientTypeToDbTypeResolver.Resolve(dbField.Type) : null) ??
                (DbType?)GlobalConfiguration.Options.EnumDefaultDatabaseType;

            // Create the parameter
            var parameter = command.CreateParameter(name, value, dbType, parameterDirection);

            // Property handler
            InvokePropertyHandler(classProperty, parameter, ref valueType, ref value);

            // Set the parameter value (in case)
            parameter.Value = (value ?? DBNull.Value);

            // Set the size
            parameter.Size = GetSize(size, dbField);

            // Type map attributes
            InvokePropertyValueAttributes(parameter, GetPropertyValueAttributes(classProperty, valueType), DbSettingMapper.Get(command.Connection));

            // Return the parameter
            return parameter;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static IDbDataParameter CreateParameterIf(string name,
            object value)
        {
            if (value is IDbDataParameter parameter)
            {
                parameter.ParameterName = name;
                return parameter;
            }

            return null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="param"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        private static void CreateParametersInternal(IDbCommand command,
            object param,
            HashSet<string> propertiesToSkip,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            var type = param.GetRuntimeType();

            // Check
            if (type.IsGenericType && type.GetGenericTypeDefinition() == StaticType.Dictionary)
            {
                throw new InvalidParameterException("The supported type of dictionary object must be of type IDictionary<string, object>.");
            }

            // Variables
            var entityClassProperties = entityType != null ? PropertyCache.Get(entityType) : default;
            var paramClassProperties = TypeCache.Get(type).IsClassType() ? PropertyCache.Get(type) : type.GetClassProperties();

            // Skip
            if (propertiesToSkip != null)
            {
                paramClassProperties = paramClassProperties?.Where(p => !propertiesToSkip.Contains(p.PropertyInfo.Name));
            }

            // Iterate
            foreach (var paramClassProperty in paramClassProperties)
            {
                var entityClassProperty = (entityType == paramClassProperty.GetDeclaringType()) ?
                    paramClassProperty :
                    entityClassProperties?
                        .FirstOrDefault(e => string.Equals(e.GetMappedName(), paramClassProperty.GetMappedName(), StringComparison.Ordinal));
                var name = paramClassProperty
                    .GetMappedName()
                    .AsUnquoted(command.Connection.GetDbSetting());
                var dbField = GetDbField(name, dbFields);
                var value = paramClassProperty.PropertyInfo.GetValue(param);
                var parameter = CreateParameterIf(name, value) ??
                    CreateParameter(command,
                        name,
                        value,
                        dbField?.Size,
                        (entityClassProperty ?? paramClassProperty),
                        dbField,
                        parameterDirection: null,
                        dbType: null,
                        fallbackType: null);
                command.Parameters.Add(parameter);
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="dictionary"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="dbFields"></param>
        private static void CreateParameters(IDbCommand command,
            IDictionary<string, object> dictionary,
            HashSet<string> propertiesToSkip,
            DbFieldCollection dbFields = null)
        {
            var dbSetting = DbSettingMapper.Get(command.Connection);
            var kvps = dictionary.Where(kvp =>
                propertiesToSkip?.Contains(kvp.Key) != true);

            // Iterate the key value pairs
            foreach (var kvp in kvps)
            {
                if (dbSetting?.SkipsUnreferencedParameters == true &&
                    !CommandTextReferencesParameter(command.CommandText, kvp.Key, dbSetting.SqlTextParameterPrefix))
                {
                    continue;
                }

                var dbField = GetDbField(kvp.Key, dbFields);
                var value = kvp.Value;
                var classProperty = (ClassProperty)null;

                // CommandParameter
                if (kvp.Value is CommandParameter commandParameter)
                {
                    value = commandParameter.Value;
                    dbField ??= GetDbField(commandParameter.Field.Name, dbFields);
                    classProperty = PropertyCache.Get(commandParameter.MappedToType, commandParameter.Field.Name, includeMappings: true);
                }
                var parameter = CreateParameterIf(kvp.Key, value) ??
                    CreateParameter(command,
                        kvp.Key,
                        value,
                        dbField?.Size,
                        classProperty,
                        dbField,
                        parameterDirection: null,
                        dbType: null,
                        fallbackType: null);
                command.Parameters.Add(parameter);
            }
        }

        /// <summary>
        /// Checks whether the given <paramref name="commandText"/> references a parameter named
        /// <paramref name="parameterName"/> via a placeholder token (e.g. <c>@Id</c>), as a whole token rather
        /// than as a substring of a longer name (e.g. <c>@Identity</c> must not match a search for <c>Id</c>).
        /// </summary>
        /// <param name="commandText">The generated SQL command text to search.</param>
        /// <param name="parameterName">The bare (unprefixed) parameter name to look for.</param>
        /// <param name="sqlTextParameterPrefix">The provider's placeholder prefix (e.g. <c>@</c>).</param>
        /// <returns>True if the command text contains a matching placeholder token.</returns>
        private static bool CommandTextReferencesParameter(string commandText,
            string parameterName,
            string sqlTextParameterPrefix)
        {
            if (string.IsNullOrEmpty(commandText) || string.IsNullOrEmpty(parameterName))
            {
                return false;
            }

            var token = string.Concat(sqlTextParameterPrefix, parameterName);
            var startIndex = 0;

            while (true)
            {
                var index = commandText.IndexOf(token, startIndex, StringComparison.OrdinalIgnoreCase);
                if (index < 0)
                {
                    return false;
                }

                var endIndex = index + token.Length;
                if (endIndex >= commandText.Length || (!char.IsLetterOrDigit(commandText[endIndex]) && commandText[endIndex] != '_'))
                {
                    return true;
                }

                startIndex = endIndex;
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="queryGroup"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        internal static void CreateParameters(IDbCommand command,
            QueryGroup queryGroup,
            HashSet<string> propertiesToSkip,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            if (queryGroup == null)
            {
                return;
            }
            CreateParameters(command, queryGroup.GetFields(traverse: true), propertiesToSkip, entityType, dbFields);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="queryFields"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        internal static void CreateParameters(this IDbCommand command,
            IEnumerable<QueryField> queryFields,
            HashSet<string> propertiesToSkip,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            if (queryFields == null)
            {
                return;
            }

            // Filter the query fields
            var filteredQueryFields = queryFields
                .Where(qf => propertiesToSkip?.Contains(qf.Field.Name) != true);

            // Iterate the filtered query fields
            foreach (var queryField in filteredQueryFields)
            {
                if (queryField.Operation == Operation.In || queryField.Operation == Operation.NotIn)
                {
                    var dbField = GetDbField(queryField.Field.Name, dbFields);
                    CreateParametersForInOperation(command, queryField, dbField);
                }
                else if (queryField.Operation == Operation.Between || queryField.Operation == Operation.NotBetween)
                {
                    var dbField = GetDbField(queryField.Field.Name, dbFields);
                    CreateParametersForBetweenOperation(command, queryField, dbField);
                }
                else
                {
                    CreateParameters(command, queryField, propertiesToSkip: null, entityType, dbFields);
                }
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="queryField"></param>
        /// <param name="propertiesToSkip"></param>
        /// <param name="entityType"></param>
        /// <param name="dbFields"></param>
        private static void CreateParameters(this IDbCommand command,
            QueryField queryField,
            HashSet<string> propertiesToSkip,
            [DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            DbFieldCollection dbFields = null)
        {
            if (queryField == null)
            {
                return;
            }

            var fieldName = queryField.Field.Name;

            // Skip
            if (propertiesToSkip?.Contains(fieldName) == true)
            {
                return;
            }

            // Variables (the value of a JSON extraction is not of the type of the JSON column)
            var isJsonExtract = queryField is JsonExtractQueryField;
            var dbField = isJsonExtract ? null : GetDbField(fieldName, dbFields);
            var value = queryField.Parameter.Value;
            var classProperty = isJsonExtract ? null : PropertyCache.Get(entityType, queryField.Field, includeMappings: true);
            var (direction, fallbackType, size) = queryField is DirectionalQueryField n ?
                (
                    n.Direction,
                    n.Parameter.DbType.HasValue ?
                        dbTypeToClientTypeResolver.Resolve(n.Parameter.DbType.Value) : null,
                    n.Size ?? dbField?.Size
                ) : default;

            // Create the parameter
            var parameter = CreateParameterIf(queryField.Parameter.Name, value) ??
                CreateParameter(command,
                    queryField.Parameter.Name,
                    value,
                    size,
                    classProperty,
                    dbField,
                    direction,
                    queryField.Parameter.DbType,
                    fallbackType);
            command.Parameters.Add(parameter);

            // Set the parameter
            queryField.DbParameter = parameter;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="queryField"></param>
        /// <param name="dbField"></param>
        private static void CreateParametersForInOperation(this IDbCommand command,
            QueryField queryField,
            DbField dbField = null)
        {
            var values = (queryField?.Parameter.Value as System.Collections.IEnumerable)?
                        .WithType<object>()
                        .AsList();
            if (values?.Count > 0)
            {
                for (var i = 0; i < values.Count; i++)
                {
                    var name = string.Concat(queryField.Parameter.Name, "_In_", i.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    var parameter = CreateParameter(command,
                        name,
                        values[i],
                        dbField?.Size,
                        classProperty: null,
                        dbField,
                        parameterDirection: null,
                        queryField.Parameter.DbType,
                        fallbackType: null);
                    command.Parameters.Add(parameter);
                }
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="command"></param>
        /// <param name="queryField"></param>
        /// <param name="dbField"></param>
        private static void CreateParametersForBetweenOperation(this IDbCommand command,
            QueryField queryField,
            DbField dbField = null)
        {
            var values = (queryField?.Parameter.Value as System.Collections.IEnumerable)?
                        .WithType<object>()
                        .AsList();
            if (values?.Count == 2)
            {
                // Left
                var leftParameter = CreateParameter(command,
                    string.Concat(queryField.Parameter.Name, "_Left"),
                    values[0],
                    dbField?.Size,
                    classProperty: null, dbField,
                    parameterDirection: null,
                    queryField.Parameter.DbType,
                    fallbackType: null);
                command.Parameters.Add(leftParameter);

                // Right
                var rightParameter = CreateParameter(command,
                    string.Concat(queryField.Parameter.Name, "_Right"),
                    values[1],
                    dbField?.Size,
                    classProperty: null,
                    dbField,
                    parameterDirection: null,
                    queryField.Parameter.DbType,
                    fallbackType: null);
                command.Parameters.Add(rightParameter);
            }
            else
            {
                throw new InvalidParameterException("The values for 'Between' and 'NotBetween' operations must be 2.");
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="classProperty"></param>
        /// <param name="parameter"></param>
        /// <param name="valueType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static object InvokePropertyHandler(ClassProperty classProperty,
            IDbDataParameter parameter,
            ref Type valueType,
            ref object value)
        {
            var propertyHandler = classProperty?.GetPropertyHandler() ??
                (valueType == null ? null : PropertyHandlerCache.Get<object>(valueType));

            if (propertyHandler != null)
            {
                var propertyHandlerSetMethod = Reflection.Compiler.GetPropertyHandlerSetMethod(propertyHandler);
                value = propertyHandlerSetMethod
                    .Invoke(propertyHandler, new[] { value,
                        PropertyHandlerSetOptions.Create(parameter,classProperty) });
                valueType = TypeCache.Get(propertyHandlerSetMethod.ReturnType).GetUnderlyingType();
            }

            return propertyHandler;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="dbField"></param>
        /// <returns></returns>
        private static bool IsPostgreSqlUserDefined(DbField dbField)
        {
            return string.Equals(dbField?.DatabaseType, "USER-DEFINED", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(dbField?.Provider, "PGSQL", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="size"></param>
        /// <param name="dbField"></param>
        private static int GetSize(int? size,
            DbField dbField)
        {
            return size.HasValue ? size.Value :
                 dbField?.Size.HasValue == true ? dbField.Size.Value : default;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="classProperty"></param>
        /// <param name="fallbackType"></param>
        /// <returns></returns>
        private static IEnumerable<PropertyValueAttribute> GetPropertyValueAttributes(ClassProperty classProperty,
            Type fallbackType)
        {
            return classProperty?.GetPropertyValueAttributes() ?? fallbackType?.GetPropertyValueAttributes();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="attributes"></param>
        /// <param name="dbSetting">The database setting currently in used.</param>
        private static void InvokePropertyValueAttributes(IDbDataParameter parameter,
            IEnumerable<PropertyValueAttribute> attributes,
            IDbSetting dbSetting)
        {
            if (attributes?.Any() != true)
            {
                return;
            }

            // In RepoDb, the only way the parameter has the 'StringConstant.UpdateParameterPrefix' prefix is when the
            // time you call the QueryField.IsForUpdate() method and it is only happening on update operations.
            var isForUpdate = parameter.ParameterName.StartsWith(StringConstant.UpdateParameterPrefix, StringComparison.OrdinalIgnoreCase) ||
                parameter.ParameterName.StartsWith(string.Concat("@", StringConstant.UpdateParameterPrefix), StringComparison.OrdinalIgnoreCase);

            foreach (var attribute in attributes)
            {
                var exclude = isForUpdate &&
                    (
                        attribute is NameAttribute ||
                        string.Equals(nameof(IDbDataParameter.ParameterName), attribute.PropertyName, StringComparison.OrdinalIgnoreCase)
                    );

                if (exclude)
                {
                    continue;
                }
                attribute.SetValue(parameter, dbSetting);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbField"></param>
        /// <param name="valueType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool AutomaticConvert(DbField dbField,
            ref Type valueType,
            ref object value)
        {
            if (valueType != null && dbField != null && IsAutomaticConversion(dbField))
            {
                var dbFieldType = TypeCache.Get(dbField.Type).GetUnderlyingType();

                if (dbFieldType != valueType && !IsAssignableWithoutConversion(value, dbFieldType))
                {
                    if (value != null)
                    {
                        value = AutomaticConvert(value, valueType, dbFieldType);
                    }

                    valueType = dbFieldType;

                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether the value can be passed as is, as it cannot be converted but is already of the target type.
        /// </summary>
        /// <param name="value">The value of the parameter.</param>
        /// <param name="targetType">The type of the column.</param>
        /// <returns><c>true</c> if the value is not <see cref="IConvertible"/> and is assignable to the target type.</returns>
        private static bool IsAssignableWithoutConversion(object value,
            Type targetType) =>
            value is not null and not IConvertible && targetType?.IsInstanceOfType(value) == true;

        /// <summary>
        ///
        /// </summary>
        /// <param name="dbField"></param>
        /// <returns></returns>
        private static bool IsAutomaticConversion(DbField dbField)
        {
            return (
                GlobalConfiguration.Options.ConversionType == ConversionType.Automatic ||
                dbField?.IsPrimary == true ||
                dbField?.IsIdentity == true
            ) &&
            dbField?.Type != null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="dbFields"></param>
        /// <returns></returns>
        private static DbField GetDbField(string fieldName,
            DbFieldCollection dbFields)
        {
            if (dbFields is null || dbFields.IsEmpty()) return null;

            var fieldNameSpan = fieldName.AsSpan();

            if (fieldNameSpan.IsEmpty || fieldNameSpan.IsWhiteSpace())
            {
                return null;
            }

            var index = fieldNameSpan.IndexOf("_In_".AsSpan(), StringComparison.OrdinalIgnoreCase);

            if (index >= 0)
            {
                fieldNameSpan = fieldNameSpan.Slice(0, index);
            }

            return dbFields.GetByName(fieldNameSpan.ToString());
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value"></param>
        /// <param name="fromType"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        private static object AutomaticConvert(object value,
            Type fromType,
            Type targetType)
        {
            if (fromType == null || targetType == null || fromType == targetType)
            {
                return value;
            }
            if (fromType == StaticType.String && targetType == StaticType.Guid)
            {
                return AutomaticConvertStringToGuid(value);
            }
            else if (fromType == StaticType.Guid && targetType == StaticType.String)
            {
                return AutomaticConvertGuidToString(value);
            }
#if NET6_0_OR_GREATER
            else if (fromType == StaticType.DateOnly && targetType == StaticType.DateTime)
            {
                return AutomaticConvertDateOnlyToDateTime(value);
            }
#endif
            else
            {
                return (value != DBNull.Value) ? Convert.ChangeType(value, targetType, System.Globalization.CultureInfo.InvariantCulture) : targetType.GetDefaultValue();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static object AutomaticConvertStringToGuid(object value)
        {
            if (value != null)
            {
                value = typeof(System.Guid)
                    .GetMethod("Parse", new[] { StaticType.String })
                    .Invoke(null, new[] { value });
            }
            return value;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static object AutomaticConvertGuidToString(object value)
        {
            return value?.ToString();
        }

#if NET6_0_OR_GREATER
        private static object AutomaticConvertDateOnlyToDateTime(object value)
        {
            return (value is DateOnly dateOnly ? dateOnly.ToDateTime(default(TimeOnly)) : null);
        }
#endif
        #endregion
    }
}
