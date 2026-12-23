#region Copyright Attributions

// Copyright (c) 2018 Michael Camara Pendon.
// Portions copyright their respective RepoDB contributors.
// Licensed under the Apache License, Version 2.0.
// See the LICENSE file in the project root for full license information.

#endregion

using RepoDb.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace RepoDb.Extensions
{
    /// <summary>
    /// Contains the extension methods for <see cref="String"/>.
    /// </summary>
    public static class StringExtension
    {
        // MA0009: single negated character class, no nested quantifiers/alternation, so it is not susceptible to catastrophic backtracking.
#pragma warning disable MA0009 // Add regex evaluation timeout
        private static readonly Regex alphaNumericRegex = new(@"[^a-zA-Z0-9]", RegexOptions.Compiled | RegexOptions.ExplicitCapture);
#pragma warning restore MA0009

        /// <summary>
        /// Joins an array string with a given separator.
        /// </summary>
        /// <param name="strings">The enumerable list of strings.</param>
        /// <param name="separator">The separator to be used.</param>
        /// <returns>A joined string from a given array of strings separated by the defined separator.</returns>
        public static string Join(this IEnumerable<string> strings,
            string separator)
        {
            return Join(strings, separator, trim: true);
        }

        /// <summary>
        /// Joins an array string with a given separator.
        /// </summary>
        /// <param name="strings">The enumerable list of strings.</param>
        /// <param name="separator">The separator to be used.</param>
        /// <param name="trim">The boolean value that indicates whether to trim each string before joining.</param>
        /// <returns>A joined string from a given array of strings separated by the defined separator.</returns>
        public static string Join(this IEnumerable<string> strings,
            string separator,
            bool trim)
        {
            if (trim)
            {
                strings = strings.Select(s => s.Trim());
            }
            return string.Join(separator, strings);
        }

        /// <summary>
        /// Removes the non-alphanumeric characters.
        /// </summary>
        /// <param name="value">The string value where the non-alphanumeric characters will be removed.</param>
        /// <returns>The alphanumeric string.</returns>
        public static string AsAlphaNumeric(this string value)
        {
            return AsAlphaNumeric(value, trim: true);
        }

        /// <summary>
        /// Removes the non-alphanumeric characters.
        /// </summary>
        /// <param name="value">The string value where the non-alphanumeric characters will be removed.</param>
        /// <param name="trim">The boolean value that indicates whether to trim the string before removing the non-alphanumeric characters.</param>
        /// <returns>The alphanumeric string.</returns>
        public static string AsAlphaNumeric(this string value,
            bool trim)
        {
            if (trim)
            {
                value = value.Trim();
            }

            return alphaNumericRegex.Replace(value, "_");
        }

        /// <summary>
        /// Check whether the string value is open-quoted.
        /// </summary>
        /// <param name="value">The string value to be checked.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>True if the value is open-quoted.</returns>
        public static bool IsOpenQuoted(this string value,
            IDbSetting dbSetting)
        {
            return dbSetting != null && value.StartsWith(dbSetting.OpeningQuote, StringComparison.Ordinal);
        }

        /// <summary>
        /// Check whether the string value is close-quoted.
        /// </summary>
        /// <param name="value">The string value to be checked.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>True if the value is close-quoted.</returns>
        public static bool IsCloseQuoted(this string value,
            IDbSetting dbSetting)
        {
            return dbSetting != null && value.EndsWith(dbSetting.ClosingQuote, StringComparison.Ordinal);
        }

        /// <summary>
        /// Unquotes a string.
        /// </summary>
        /// <param name="value">The string value to be unqouted.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The unquoted string.</returns>
        public static string AsUnquoted(this string value,
            IDbSetting dbSetting)
        {
            return AsUnquoted(value, trim: false, dbSetting);
        }

        /// <summary>
        /// Unquotes a string.
        /// </summary>
        /// <param name="value">The string value to be unqouted.</param>
        /// <param name="trim">The boolean value that indicates whether to trim the string before unquoting.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The unquoted string.</returns>
        public static string AsUnquoted(this string value,
            bool trim,
            IDbSetting dbSetting)
        {
            if (dbSetting == null)
            {
                return value;
            }

            if (value.IndexOf(CharConstant.Period) < 0)
            {
                return value.AsUnquotedInternal(trim, dbSetting);
            }
            else
            {
                var splitted = value.Split(CharConstant.Period);
                return splitted.Select(s => s.AsUnquotedInternal(trim, dbSetting)).Join(CharConstant.Period.ToString());
            }
        }

        /// <summary>
        /// Unquotes a string.
        /// </summary>
        /// <param name="value">The string value to be unqouted.</param>
        /// <param name="trim">The boolean value that indicates whether to trim the string before quoting.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The unquoted string.</returns>
        private static string AsUnquotedInternal(this string value,
            bool trim,
            IDbSetting dbSetting)
        {
            if (!string.IsNullOrWhiteSpace(dbSetting.OpeningQuote))
            {
                value = value.Replace(dbSetting.OpeningQuote, string.Empty);
            }
            if (!string.IsNullOrWhiteSpace(dbSetting.ClosingQuote))
            {
                value = value.Replace(dbSetting.ClosingQuote, string.Empty);
            }
            if (trim)
            {
                value = value.Trim();
            }
            return value;
        }

        /// <summary>
        /// Quotes a string.
        /// </summary>
        /// <param name="value">The string value to be quoted.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The quoted string.</returns>
        public static string AsQuoted(this string value,
            IDbSetting dbSetting)
        {
            return AsQuoted(value, trim: false, ignoreSchema: false, dbSetting);
        }

        /// <summary>
        /// Quotes a string.
        /// </summary>
        /// <param name="value">The string value to be quoted.</param>
        /// <param name="trim">The boolean value that indicates whether to trim the string before quoting.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The quoted string.</returns>
        public static string AsQuoted(this string value,
            bool trim,
            IDbSetting dbSetting)
        {
            return AsQuoted(value, trim, ignoreSchema: false, dbSetting);
        }

        /// <summary>
        /// Quotes a string.
        /// </summary>
        /// <param name="value">The string value to be quoted.</param>
        /// <param name="trim">The boolean value that indicates whether to trim the string before quoting.</param>
        /// <param name="ignoreSchema">The boolean value that indicates whether to ignore the schema.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The quoted string.</returns>
        public static string AsQuoted(this string value,
            bool trim,
            bool ignoreSchema,
            IDbSetting dbSetting)
        {
            if (dbSetting == null)
            {
                return value;
            }
            if (trim)
            {
                value = value.Trim();
            }
            var firstIndex = value.IndexOf(CharConstant.Period);
            if (ignoreSchema || firstIndex < 0)
            {
                return value.AsQuotedInternal(dbSetting);
            }
            else
            {
                return AsQuotedForDatabaseSchemaTableInternal(value, dbSetting);
            }
        }

        /// <summary>
        /// Quotes a string for database, schema and a table. The parts are separated by the periods that are not inside of a quoted part, so a quoted
        /// part can have periods on its own (i.e.: <c>[dbo].[Dotted.Table.Name]</c>). An unquoted value is read as <c>Database.Schema.Table</c>.
        /// </summary>
        /// <param name="value">The string value to be quoted.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The quoted string.</returns>
        private static string AsQuotedForDatabaseSchemaTableInternal(this string value,
            IDbSetting dbSetting)
        {
            var parts = new List<string>();
            var current = new System.Text.StringBuilder(value.Length);
            var opening = dbSetting.OpeningQuote;
            var closing = dbSetting.ClosingQuote;
            var isQuoted = false;
            var index = 0;
            while (index < value.Length)
            {
                if (isQuoted)
                {
                    if (string.CompareOrdinal(value, index, closing, 0, closing.Length) == 0)
                    {
                        current.Append(closing);
                        index += closing.Length;
                        isQuoted = false;
                        continue;
                    }
                }
                else if (current.Length == 0 && string.CompareOrdinal(value, index, opening, 0, opening.Length) == 0)
                {
                    current.Append(opening);
                    index += opening.Length;
                    isQuoted = true;
                    continue;
                }
                else if (value[index] == CharConstant.Period)
                {
                    parts.Add(current.ToString());
                    current.Clear();
                    index++;
                    continue;
                }
                current.Append(value[index]);
                index++;
            }
            parts.Add(current.ToString());
#if NETSTANDARD2_0
            return string.Join(CharConstant.Period.ToString(), parts.Select(part => part.AsQuotedInternal(dbSetting)));
#else
            return string.Join(CharConstant.Period, parts.Select(part => part.AsQuotedInternal(dbSetting)));
#endif
        }

        /// <summary>
        /// Quotes a string.
        /// </summary>
        /// <param name="value">The string value to be quoted.</param>
        /// <param name="dbSetting">The currently in used <see cref="IDbSetting"/> object.</param>
        /// <returns>The quoted string.</returns>
        private static string AsQuotedInternal(this string value,
            IDbSetting dbSetting)
        {
            var opening = dbSetting.OpeningQuote ?? string.Empty;
            var closing = dbSetting.ClosingQuote ?? string.Empty;
            if (closing.Length == 0)
            {
                return string.Concat(opening, value);
            }

            // An enclosing pair of quotes means that the caller has quoted the name already.
            if (value.Length >= opening.Length + closing.Length &&
                value.StartsWith(opening, StringComparison.Ordinal) &&
                value.EndsWith(closing, StringComparison.Ordinal))
            {
                var inner = value.Substring(opening.Length, value.Length - opening.Length - closing.Length);

                // Already a single, properly escaped identifier (every embedded closing quote is doubled).
                if (inner.Replace(string.Concat(closing, closing), string.Empty)
                    .IndexOf(closing, StringComparison.Ordinal) < 0)
                {
                    return value;
                }
                value = inner;
            }

            // Escape every embedded closing quote so the result is always exactly one identifier.
            return string.Concat(opening, value.Replace(closing, string.Concat(closing, closing)), closing);
        }

        /// <summary>
        /// Returns the string as a field name in the database.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used.</param>
        /// <returns>The string value represented as database field.</returns>
        public static string AsField(this string value,
            IDbSetting dbSetting)
        {
            return AsField(value, functionFormat: null, dbSetting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="functionFormat"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        public static string AsField(this string value,
            string functionFormat,
            IDbSetting dbSetting)
        {
            return string.IsNullOrWhiteSpace(functionFormat) ? value.AsQuoted(trim: true, ignoreSchema: true, dbSetting) :
                string.Format(System.Globalization.CultureInfo.InvariantCulture, functionFormat, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting));
        }

        /// <summary>
        /// Returns the string as a parameter placeholder token suitable for embedding directly into a generated SQL
        /// command text (e.g. the "@Name" in <c>... VALUES (@Name)</c>), using <see cref="IDbSetting.SqlTextParameterPrefix"/>.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <returns>The string value represented as a SQL text parameter placeholder.</returns>
        public static string AsParameter(this string value)
        {
            return AsParameter(value, 0, dbSetting: null);
        }

        /// <summary>
        /// Returns the string as a parameter placeholder token suitable for embedding directly into a generated SQL
        /// command text (e.g. the "@Name" in <c>... VALUES (@Name)</c>), using <see cref="IDbSetting.SqlTextParameterPrefix"/>.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used.</param>
        /// <returns>The string value represented as a SQL text parameter placeholder.</returns>
        public static string AsParameter(this string value,
            IDbSetting dbSetting)
        {
            return AsParameter(value, 0, dbSetting);
        }

        /// <summary>
        /// Returns the string as a parameter placeholder token suitable for embedding directly into a generated SQL
        /// command text (e.g. the "@Name" in <c>... VALUES (@Name)</c>), using <see cref="IDbSetting.SqlTextParameterPrefix"/>.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="index">The parameter index.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used.</param>
        /// <returns>The string value represented as a SQL text parameter placeholder.</returns>
        public static string AsParameter(this string value,
            int index,
            IDbSetting dbSetting)
        {
            return AsParameterWithPrefix(value, index, dbSetting, dbSetting?.SqlTextParameterPrefix ?? "@");
        }

        /// <summary>
        /// Returns the string as the actual value to be assigned to a real <see cref="System.Data.Common.DbParameter.ParameterName"/>
        /// property, using <see cref="IDbSetting.ParameterPrefix"/>. This is intentionally distinct from <see cref="AsParameter(string, int, IDbSetting)"/>,
        /// which builds the placeholder token used in the generated SQL command text - the two only differ for providers
        /// (e.g. ClickHouse) whose driver binds parameters by their bare name.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used.</param>
        /// <returns>The string value represented as an actual database parameter name.</returns>
        internal static string AsParameterName(this string value,
            IDbSetting dbSetting)
        {
            return AsParameterName(value, 0, dbSetting);
        }

        /// <summary>
        /// Returns the string as the actual value to be assigned to a real <see cref="System.Data.Common.DbParameter.ParameterName"/>
        /// property, using <see cref="IDbSetting.ParameterPrefix"/>. This is intentionally distinct from <see cref="AsParameter(string, int, IDbSetting)"/>,
        /// which builds the placeholder token used in the generated SQL command text - the two only differ for providers
        /// (e.g. ClickHouse) whose driver binds parameters by their bare name.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="index">The parameter index.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used.</param>
        /// <returns>The string value represented as an actual database parameter name.</returns>
        internal static string AsParameterName(this string value,
            int index,
            IDbSetting dbSetting)
        {
            return AsParameterWithPrefix(value, index, dbSetting, dbSetting?.ParameterPrefix ?? "@");
        }

        /// <summary>
        /// Shared core used by <see cref="AsParameter(string, int, IDbSetting)"/> and <see cref="AsParameterName(string, int, IDbSetting)"/>.
        /// </summary>
        /// <param name="value">The string to be converted.</param>
        /// <param name="index">The parameter index.</param>
        /// <param name="dbSetting">The <see cref="IDbSetting"/> object to be used (for unquoting only).</param>
        /// <param name="parameterPrefix">The prefix to apply - may be <see cref="string.Empty"/> (e.g. ClickHouse).</param>
        /// <returns>The prefixed string value.</returns>
        private static string AsParameterWithPrefix(string value,
            int index,
            IDbSetting dbSetting,
            string parameterPrefix)
        {
            var alreadyPrefixed = !string.IsNullOrEmpty(parameterPrefix) &&
                value.StartsWith(parameterPrefix, StringComparison.OrdinalIgnoreCase);

            value = string.Concat(parameterPrefix,
                (alreadyPrefixed ? value.Substring(parameterPrefix.Length) : value)
                .AsUnquoted(trim: true, dbSetting).AsAlphaNumeric());
            value = index > 0 ? string.Concat(value, "_", index.ToString(System.Globalization.CultureInfo.InvariantCulture)) : value;

            return value;
        }

#if NETSTANDARD2_0
        /// <summary>
        /// Returns a value indicating whether a specified string occurs within this string, using the specified comparison rules.
        /// </summary>
        /// <param name="value">The string to be contained.</param>
        /// <param name="stringToSeek">The string to seek.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
        /// <returns>true if the value parameter occurs within this string, or if value is the empty string (""); otherwise, false.</returns>
        public static bool Contains(this string value,
            string stringToSeek,
            StringComparison comparisonType)
        {
            return value?.IndexOf(stringToSeek, comparisonType) >= 0;
        }
#endif

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="leftAlias"></param>
        /// <param name="rightAlias"></param>
        /// <param name="dbSetting"></param>
        /// <param name="considerNulls"></param>
        /// <returns></returns>
        internal static string AsJoinQualifier(this string value,
            string leftAlias,
            string rightAlias,
            bool considerNulls,
            IDbSetting dbSetting)
        {
            return considerNulls ? AsJoinQualifierWithNullChecks(value, leftAlias, rightAlias, dbSetting) :
                AsJoinQualifierWithoutNullChecks(value, leftAlias, rightAlias, dbSetting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="leftAlias"></param>
        /// <param name="rightAlias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static string AsJoinQualifierWithoutNullChecks(this string value,
            string leftAlias,
            string rightAlias,
            IDbSetting dbSetting)
        {
            return string.Concat(leftAlias, CharConstant.Period, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting), " = ",
                rightAlias, CharConstant.Period, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="leftAlias"></param>
        /// <param name="rightAlias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        private static string AsJoinQualifierWithNullChecks(this string value,
            string leftAlias,
            string rightAlias,
            IDbSetting dbSetting)
        {
            var qualifiersWithoutNullChecks = AsJoinQualifierWithoutNullChecks(value, leftAlias, rightAlias, dbSetting);
            var qualifiersWithNullChecks = string.Concat("(", leftAlias, CharConstant.Period, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting), " IS NULL",
                " AND ", rightAlias, CharConstant.Period, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting), " IS NULL)");
            return string.Concat("(", qualifiersWithoutNullChecks, " OR ", qualifiersWithNullChecks, ")");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="alias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string AsAliasField(this string value,
            string alias,
            IDbSetting dbSetting)
        {
            return string.Concat(alias, CharConstant.Period, value.AsQuoted(trim: true, ignoreSchema: true, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="index"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string AsParameterAsField(this string value,
            int index,
            IDbSetting dbSetting)
        {
            return string.Concat(AsParameter(value, index, dbSetting), " AS ", AsField(value, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="index"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string AsFieldAndParameter(this string value,
            int index,
            IDbSetting dbSetting)
        {
            return string.Concat(AsField(value, dbSetting), " = ", AsParameter(value, index, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="leftAlias"></param>
        /// <param name="rightAlias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static string AsFieldAndAliasField(this string value,
            string leftAlias,
            string rightAlias,
            IDbSetting dbSetting)
        {
            return string.Concat(
                (string.IsNullOrWhiteSpace(leftAlias) ? string.Empty : string.Concat(leftAlias, CharConstant.Period)), AsField(value, dbSetting), " = ",
                (string.IsNullOrWhiteSpace(rightAlias) ? string.Empty : string.Concat(rightAlias, CharConstant.Period)), AsField(value, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static IEnumerable<string> AsFields(this IEnumerable<string> values,
            IDbSetting dbSetting)
        {
            return values?.Select(value => value.AsField(dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="alias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static IEnumerable<string> AsAliasFields(this IEnumerable<string> values,
            string alias,
            IDbSetting dbSetting)
        {
            return values?.Select(value => value.AsAliasField(alias, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="leftAlias"></param>
        /// <param name="rightAlias"></param>
        /// <param name="dbSetting"></param>
        /// <returns></returns>
        internal static IEnumerable<string> AsFieldsAndAliasFields(this IEnumerable<string> values,
            string leftAlias,
            string rightAlias,
            IDbSetting dbSetting)
        {
            return values?.Select(value => value.AsFieldAndAliasField(leftAlias, rightAlias, dbSetting));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        internal static void ThrowIfNullOrEmpty<T>(T obj)
        {
            ThrowIfNullOrEmpty(obj, argument: null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="argument"></param>
        internal static void ThrowIfNullOrEmpty<T>(T obj,
            string argument)
        {
            if (obj == null)
            {
                if (string.IsNullOrEmpty(argument))
                {
                    throw new ArgumentNullException(nameof(argument));
                }
                else
                {
                    throw new ArgumentNullException(argument);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal static void ThrowIfNullOrWhiteSpace(string value)
        {
            ThrowIfNullOrWhiteSpace(value, argument: null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="argument"></param>
        internal static void ThrowIfNullOrWhiteSpace(string value,
            string argument)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(argument))
            {
                throw new ArgumentException("The value is either null or whitespace.", nameof(argument));
            }
            else
            {
                throw new ArgumentException("The value is either null or whitespace.", argument);
            }
        }
    }
}
