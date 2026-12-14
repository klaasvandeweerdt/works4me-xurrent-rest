using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Works4me.Xurrent.Rest.Attributes;

namespace Works4me.Xurrent.Rest.Serialization
{
    /// <summary>
    /// Caches mapped properties and compiled accessors used by the object converter.
    /// </summary>
    /// <typeparam name="T">The object type whose properties are mapped.</typeparam>
    internal static class XurrentPropertyMetadata<T> where T : class
    {
        /// <summary>
        /// Gets the mapped properties indexed by their Xurrent field names.
        /// </summary>
        internal static readonly Dictionary<string, Property> Properties = CreateProperties();

        /// <summary>
        /// Builds the field map and compiles the property accessors for <typeparamref name="T"/>.
        /// </summary>
        /// <returns>The property metadata indexed by GraphQL field name.</returns>
        private static Dictionary<string, Property> CreateProperties()
        {
            Dictionary<string, Property> properties = new(StringComparer.Ordinal);

            foreach (PropertyInfo property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                XurrentFieldAttribute? attribute = property.GetCustomAttribute<XurrentFieldAttribute>();

                if (attribute is not null)
                    properties.Add(attribute.FieldName, new Property(property));
            }

            return properties;
        }

        /// <summary>
        /// Holds a mapped property's type and compiled accessors.
        /// </summary>
        internal sealed class Property
        {
            /// <summary>
            /// Gets the declared CLR type used to serialize and deserialize the property.
            /// </summary>
            internal Type PropertyType { get; }

            /// <summary>
            /// Gets the compiled delegate that reads the property from an instance.
            /// </summary>
            internal Func<T, object?> GetValue { get; }

            /// <summary>
            /// Gets the compiled delegate that assigns the deserialized value to an instance.
            /// </summary>
            internal Action<T, object?> SetValue { get; }

            /// <summary>
            /// Initializes the accessors for a mapped property.
            /// </summary>
            /// <param name="property">The mapped CLR property.</param>
            internal Property(PropertyInfo property)
            {
                // Retrieve the declaration so inherited properties retain their private accessors.
                property = property.DeclaringType!.GetProperty(property.Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)!;
                PropertyType = property.PropertyType;
                ParameterExpression instance = Expression.Parameter(typeof(T), "instance");
                ParameterExpression value = Expression.Parameter(typeof(object), "value");
                MemberExpression access = Expression.Property(instance, property);

                GetValue = property.GetGetMethod(true) is not null
                    ? Expression.Lambda<Func<T, object?>>(Expression.Convert(access, typeof(object)), instance).Compile()
                    : _ => throw new ArgumentException("Property get method was not found.");

                SetValue = property.GetSetMethod(true) is not null
                    ? Expression.Lambda<Action<T, object?>>(Expression.Assign(access, Expression.Convert(value, PropertyType)), instance, value).Compile()
                    : (_, __) => throw new ArgumentException("Property set method was not found.");
            }
        }
    }
}
