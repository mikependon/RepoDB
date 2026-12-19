#region Copyright Attributions

// Copyright (c) 2020 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using System.Diagnostics.CodeAnalysis;
using System;
using System.Linq.Expressions;
using System.Reflection;
using RepoDb.Extensions;

namespace RepoDb.Reflection
{
    internal partial class Compiler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        internal static Action<object, object> CompileDataEntityPropertySetter([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            Field field)
        {
            // Get the entity property
            var property = entityType.GetMappedProperty(field.Name)?.PropertyInfo;

            // Return the function
            return CompileDataEntityPropertySetter(entityType,
                property,
                property?.PropertyType ?? field.Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="property"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        internal static Action<object, object> CompileDataEntityPropertySetter([DynamicallyAccessedMembers(Trimming.Entity)] Type entityType,
            PropertyInfo property,
            Type targetType)
        {
            // Check the property first
            if (property == null)
            {
                return null;
            }

            // Make sure we can write
            if (!property.CanWrite)
            {
                return null;
            }

            // Variables for argument
            var valueParameter = Expression.Parameter(StaticType.Object, "value");

            // Conversion (if needed)
            var valueExpression = ConvertExpressionToTypeExpression(
                GetConverterToTypeExpression(valueParameter, TypeCache.Get(targetType).GetUnderlyingType()), targetType);

            // Property Handler
            if (TypeCache.Get(entityType).IsClassType())
            {
                var classProperty = PropertyCache.Get(entityType, property, includeMappings: true);
                valueExpression = ConvertExpressionToPropertyHandlerSetExpression(valueExpression,
parameterExpression: null, classProperty, targetType ?? classProperty.PropertyInfo.PropertyType);
                valueExpression = ConvertExpressionToAssignableExpression(valueExpression, property.PropertyType);
            }

            // Assign the value into DataEntity.Property
            var entityParameter = Expression.Parameter(StaticType.Object, "entity");
            var propertyAssignment = Expression.Call(Expression.Convert(entityParameter, entityType), property.SetMethod,
                valueExpression);

            // Return function
            return Expression.Lambda<Action<object, object>>(propertyAssignment,
                entityParameter, valueParameter).Compile();
        }

        /// <summary>
        /// Casts the expression into the type of the property when it cannot be assigned to it as is, i.e.: when the
        /// <c>Set</c> method of a property handler returns a more general type than the type of the property.
        /// </summary>
        /// <param name="expression">The expression of the value.</param>
        /// <param name="propertyType">The type of the property.</param>
        /// <returns>The assignable expression.</returns>
        private static Expression ConvertExpressionToAssignableExpression(Expression expression,
            Type propertyType) =>
            propertyType.IsAssignableFrom(expression.Type) ? expression : ConvertExpressionToTypeExpression(expression, propertyType);
    }
}
