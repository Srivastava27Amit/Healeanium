using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace WebUIFramework.Utils
{
    public static class StringValueExtensions
    {
        /// <summary>
        /// From a Enum value gives the String Value attribute.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static string ToStringValue(this Enum value)
        {
            StringValueAttribute[] attributes = (StringValueAttribute[])value.GetType().GetField(value.ToString()).GetCustomAttributes(typeof(StringValueAttribute), false);
            return ((attributes != null) && (attributes.Length > 0)) ? attributes[0].Value : value.ToString();
        }
        public static string RemoveSpaces(this string value)
        {
            return value.Replace(" ","");
        }
        /// <summary>
        /// From a Enum value gives the String Values array.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static string[] ToStringValues(this Enum value)
        {
            StringValueAttribute[] attributes = (StringValueAttribute[])value.GetType().GetField(value.ToString()).GetCustomAttributes(typeof(StringValueAttribute), false);
            return ((attributes != null) && (attributes.Length > 0)) ? attributes.Select(x => x.Value).ToArray() : default(string[]);
        }

        /// <summary>
        /// Given a string search the enum value associated.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value">The string.</param>
        /// <returns></returns>
        public static T ToEnum<T>(this string value)
        {
            foreach (T item in Enum.GetValues(typeof(T)))
            {
                StringValueAttribute[] attributes = (StringValueAttribute[])item.GetType().GetField(item.ToString()).GetCustomAttributes(typeof(StringValueAttribute), false);
                if (attributes.Any(x => x.Value.Equals(value)))
                {
                    return item;
                }
            }

            return (T)Enum.Parse(typeof(T), value, true);
        }

        public static bool IsDate(this string value, string format = null)
        {
            DateTime dateTime;

            return format == null ?
                DateTime.TryParse(value, out dateTime) :
                DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
        }
    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public sealed class StringValueAttribute : Attribute
    {
        #region - Properties -

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; private set; }

        #endregion - Properties -

        #region - Constructors -

        /// <summary>
        /// Initializes a new instance of the <see cref="StringValueAttribute"/> class.
        /// </summary>
        /// <param name="value">The value.</param>
        public StringValueAttribute(string value)
        {
            this.Value = value;
        }

        #endregion - Constructors -

        #region - Methods -

        /// <summary>
        /// Gets the attribute value for a given property.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyLambda">The property lambda.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static string Get<T>(Expression<Func<T>> propertyLambda)
        {
            return (string)AttributeUtils.Get(propertyLambda, typeof(StringValueAttribute), "Value");
        }

        #endregion - Methods -
    }

    public static class AttributeUtils
    {
        #region - Methods -

        /// <summary>
        /// From a lambda expresion of a property, return the property info.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyLambda">The lambda expression of the property.</param>
        /// <returns>Property info of the property</returns>
        /// <exception cref="System.ArgumentException">
        /// </exception>
        public static PropertyInfo GetPropertyInfo<T>(Expression<Func<T>> propertyLambda)
        {
            MemberExpression member = propertyLambda.Body as MemberExpression;
            if (member == null)
            {
                throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Expression '{0}' doesn't refers to a property.", propertyLambda.ToString()));
            }
            PropertyInfo propInfo = member.Member as PropertyInfo;
            if (propInfo == null)
            {
                throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Expression '{0}' refers to a field, not a property.", propertyLambda.ToString()));
            }
            return propInfo;
        }

        /// <summary>
        /// Gets the custom attributes.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyLambda">The property lambda.</param>
        /// <param name="attributeType">Type of the attribute.</param>
        public static object[] GetCustomAttributes<T>(Expression<Func<T>> propertyLambda, Type attributeType)
        {
            PropertyInfo info = GetPropertyInfo(propertyLambda);
            return attributeType == null ? info.GetCustomAttributes(true) : info.GetCustomAttributes(attributeType, true);
        }

        /// <summary>
        /// Gets the custom attribute.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyLambda">The property lambda.</param>
        /// <param name="attributeType">Type of the attribute.</param>
        public static object GetCustomAttribute<T>(Expression<Func<T>> propertyLambda, Type attributeType)
        {
            PropertyInfo info = GetPropertyInfo(propertyLambda);
            return info.GetCustomAttribute(attributeType, true);
        }

        /// <summary>
        /// From the lambda expression of a property, return the value of a custom attribute.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyLambda">The property lambda.</param>
        /// <param name="attributeType">Type of the custom attribute.</param>
        /// <param name="propertyName">Name of the property.</param>
        public static object Get<T>(Expression<Func<T>> propertyLambda, Type attributeType, string propertyName)
        {
            object attribute = GetCustomAttribute(propertyLambda, attributeType);
            PropertyInfo info = attributeType.GetProperty(propertyName);
            return info.GetValue(attribute);
        }

        #endregion - Methods -
    }

    public static class CollectionUtils
    {
        public static T GetSingleItem<T>(this IEnumerable<T> source, Func<T, bool> func, string message = "no matching item found")
        {
            T item = source.SingleOrDefault(func);
            if (item == null)
            {
                throw new InvalidOperationException(message);
            }

            return item;
        }

        public static IEnumerable<T> Repeat<T>(Func<T> func, int count)
        {
            return Enumerable.Range(0, count).Select(_ => func()).ToList();
        }

        public static void ValidateMatchRegexes(this IEnumerable<IEnumerable<string>> values, IEnumerable<IEnumerable<string>> patterns)
        {
            foreach (var pair in values.Zip(patterns, Tuple.Create))
            {
                ValidateMatchRegexes(pair.Item1, pair.Item2);
            }
        }

        public static void ValidateMatchRegexes(this IEnumerable<string> values, IEnumerable<string> patterns)
        {
            foreach (var pair in values.Zip(patterns, Tuple.Create))
            {
                pair.Item1.Should().MatchRegex(pair.Item2);
            }
        }

        public static string GetValue(this NameValueCollection collection, string key, bool throwExceptionOnFail = true)
        {
            string value = collection[key];
            if (value == null && throwExceptionOnFail)
            {
                throw new KeyNotFoundException($"'{key}' was not found!");
            }

            return value;
        }
    }
}