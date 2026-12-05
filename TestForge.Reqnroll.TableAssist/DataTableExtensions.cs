using Reqnroll;
using Reqnroll.Assist;
using System.Globalization;
using System.Reflection;

namespace TestForge.Reqnroll.TableAssist
{
    public static class DataTableExtensions
    {
        private const BindingFlags PropertyBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreCase;
        private static readonly string[] PropertyColumnNames = ["property", "field"];
        private const string BackingFieldNameFormat = "<{0}>k__BackingField";

        /// <summary>
        /// Creates a list of objects from a Reqnroll DataTable. 
        /// Supports mapping to properties with private setters or read-only backing fields.
        /// </summary>
        /// <typeparam name="T">The type of object to create. Must have a parameterless constructor.</typeparam>
        /// <param name="table">The Reqnroll DataTable containing the data rows.</param>
        /// <returns>A list of instances of type <typeparamref name="T"/> populated with data from the table.</returns>
        public static List<T> CreateSet<T>(this DataTable table)
        {
            return CreateSet<T>(table, new TableMappingOptions());
        }

        /// <summary>
        /// Creates a list of objects using explicit mapping options.
        /// </summary>
        public static List<T> CreateSet<T>(this DataTable table, TableMappingOptions options)
        {
            ArgumentNullException.ThrowIfNull(table);
            ArgumentNullException.ThrowIfNull(options);

            var items = new List<T>();

            foreach (var row in table.Rows)
            {
                var instance = CreateInstance<T>();
                foreach (var header in table.Header)
                {
                    SetProperty(instance, header, row[header], options);
                }

                items.Add(instance);
            }

            return items;
        }

        /// <summary>
        /// Creates a list of objects from a Reqnroll DataTable using a custom factory method.
        /// Supports mapping to properties with private setters or read-only backing fields.
        /// Useful when the type requires constructor parameters or custom initialization logic.
        /// </summary>
        /// <typeparam name="T">The type of object to create.</typeparam>
        /// <param name="table">The Reqnroll DataTable containing the data rows.</param>
        /// <param name="factory">A factory function that creates instances of type <typeparamref name="T"/>.</param>
        /// <returns>A list of instances of type <typeparamref name="T"/> populated with data from the table.</returns>
        public static List<T> CreateSet<T>(this DataTable table, Func<T> factory)
        {
            return CreateSet(table, factory, new TableMappingOptions());
        }

        /// <summary>
        /// Creates a list of objects using a factory and explicit mapping options.
        /// </summary>
        public static List<T> CreateSet<T>(this DataTable table, Func<T> factory, TableMappingOptions options)
        {
            ArgumentNullException.ThrowIfNull(table);
            ArgumentNullException.ThrowIfNull(factory);
            ArgumentNullException.ThrowIfNull(options);

            var items = new List<T>();

            foreach (var row in table.Rows)
            {
                var instance = factory() ?? throw new InvalidOperationException("The mapping factory returned null.");
                foreach (var header in table.Header)
                {
                    SetProperty(instance, header, row[header], options);
                }

                items.Add(instance);
            }

            return items;
        }

        /// <summary>
        /// Creates a single instance of an object from a Reqnroll DataTable.
        /// Automatically detects if the table is horizontal (headers as properties) or vertical (Property/Value columns).
        /// Invokes a usable parameterless constructor or throws with guidance to use a factory overload.
        /// </summary>
        /// <typeparam name="T">The type of object to create.</typeparam>
        /// <param name="table">The Reqnroll DataTable containing the data.</param>
        /// <returns>A single instance of type <typeparamref name="T"/>.</returns>
        public static T CreateInstance<T>(this DataTable table)
        {
            return CreateInstance<T>(table, new TableMappingOptions());
        }

        /// <summary>
        /// Creates a single instance using explicit mapping options.
        /// </summary>
        public static T CreateInstance<T>(this DataTable table, TableMappingOptions options)
        {
            ArgumentNullException.ThrowIfNull(table);
            ArgumentNullException.ThrowIfNull(options);
            ValidateInstanceTable(table);

            var instance = CreateInstance<T>();

            if (IsVerticalTable(table))
            {
                foreach (var row in table.Rows)
                {
                    SetProperty(instance, row[0], row[1], options);
                }
            }
            else
            {
                var row = table.Rows[0];
                foreach (var header in table.Header)
                {
                    SetProperty(instance, header, row[header], options);
                }
            }

            return instance;
        }

        /// <summary>
        /// Creates a single instance of an object from a Reqnroll DataTable using a custom factory method.
        /// Automatically detects if the table is horizontal (headers as properties) or vertical (Property/Value columns).
        /// Useful when the type requires constructor parameters or custom initialization logic.
        /// </summary>
        /// <typeparam name="T">The type of object to create.</typeparam>
        /// <param name="table">The Reqnroll DataTable containing the data.</param>
        /// <param name="factory">A factory function that creates an instance of type <typeparamref name="T"/>.</param>
        /// <returns>A single instance of type <typeparamref name="T"/> populated with data from the table.</returns>
        public static T CreateInstance<T>(this DataTable table, Func<T> factory)
        {
            return CreateInstance(table, factory, new TableMappingOptions());
        }

        /// <summary>
        /// Creates a single instance using a factory and explicit mapping options.
        /// </summary>
        public static T CreateInstance<T>(this DataTable table, Func<T> factory, TableMappingOptions options)
        {
            ArgumentNullException.ThrowIfNull(table);
            ArgumentNullException.ThrowIfNull(factory);
            ArgumentNullException.ThrowIfNull(options);
            ValidateInstanceTable(table);

            var instance = factory() ?? throw new InvalidOperationException("The mapping factory returned null.");

            if (IsVerticalTable(table))
            {
                foreach (var row in table.Rows)
                {
                    SetProperty(instance, row[0], row[1], options);
                }
            }
            else
            {
                var row = table.Rows[0];
                foreach (var header in table.Header)
                {
                    SetProperty(instance, header, row[header], options);
                }
            }

            return instance;
        }

        /// <summary>
        /// Creates an instance of type T by invoking a usable parameterless constructor.
        /// </summary>
        private static T CreateInstance<T>()
        {
            try
            {
                return Activator.CreateInstance<T>();
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    $"Could not create an instance of '{typeof(T).FullName}'. Use the factory overload and provide a factory method.",
                    exception);
            }
        }

        /// <summary>
        /// Sets a property value on an instance using reflection. 
        /// If the property is read-only, it attempts to set the value via the C# compiler-generated backing field.
        /// Also supports setting public fields directly.
        /// </summary>
        /// <typeparam name="T">The type of the instance.</typeparam>
        /// <param name="instance">The object instance to modify.</param>
        /// <param name="propertyName">The name of the property or field to set.</param>
        /// <param name="valueString">The string value from the DataTable to be converted and assigned.</param>
        /// <exception cref="InvalidOperationException">Thrown if the property cannot be set or conversion fails.</exception>
        private static void SetProperty<T>(T instance, string propertyName, string valueString, TableMappingOptions options)
        {
            var property = typeof(T).GetProperty(propertyName, PropertyBindingFlags);
            if (property != null)
            {
                try
                {
                    var value = ConvertValue(propertyName, valueString, property.PropertyType);
                    SetPropertyValue(instance, property, value);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to set property '{propertyName}' with value '{valueString}'.", ex);
                }
                return;
            }

            // If no property found, try to find a field
            var field = typeof(T).GetField(propertyName, PropertyBindingFlags);
            if (field != null)
            {
                try
                {
                    var value = ConvertValue(propertyName, valueString, field.FieldType);
                    field.SetValue(instance, value);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to set field '{propertyName}' with value '{valueString}'.", ex);
                }
                return;
            }

            if (options.ThrowOnUnknownMembers)
            {
                throw new InvalidOperationException($"No property or field named '{propertyName}' was found on type '{typeof(T).FullName}'.");
            }
        }

        private static void SetPropertyValue<T>(T instance, PropertyInfo property, object value)
        {
            if (property.CanWrite)
            {
                property.SetValue(instance, value);
            }
            else
            {
                TrySetBackingField(instance, property.Name, value);
            }
        }

        private static void TrySetBackingField<T>(T instance, string propertyName, object value)
        {
            var backingFieldName = string.Format(BackingFieldNameFormat, propertyName);
            var backingField = typeof(T).GetField(backingFieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (backingField != null)
            {
                backingField.SetValue(instance, value);
            }
        }

        /// <summary>
        /// Converts a string value to the target type using Reqnroll's registered Value Retrievers.
        /// Falls back to <see cref="Convert.ChangeType(object, Type, IFormatProvider)"/> if no retriever is found.
        /// </summary>
        /// <param name="propertyName">Name of the property (used for mapping).</param>
        /// <param name="valueString">The raw string value from the table.</param>
        /// <param name="targetType">The target Type to convert the string into.</param>
        /// <returns>The converted object value.</returns>
        private static object ConvertValue(string propertyName, string valueString, Type targetType)
        {
            var keyValuePair = new KeyValuePair<string, string>(propertyName, valueString);

            foreach (var retriever in Service.Instance.ValueRetrievers)
            {
                if (retriever.CanRetrieve(keyValuePair, targetType, targetType))
                {
                    return retriever.Retrieve(keyValuePair, targetType, targetType);
                }
            }

            return Convert.ChangeType(value: valueString, targetType, CultureInfo.InvariantCulture);
        }

        private static void ValidateInstanceTable(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                throw new ArgumentException("A DataTable used to create a single instance must contain at least one row.", nameof(table));
            }

            if (IsVerticalTable(table))
            {
                if (table.Header.Count != 2)
                {
                    throw new ArgumentException("Vertical tables must contain exactly two columns: Property/Field and Value.", nameof(table));
                }

                return;
            }

            if (table.Rows.Count != 1)
            {
                throw new ArgumentException("Horizontal tables used to create a single instance must contain exactly one data row.", nameof(table));
            }
        }

        private static bool IsVerticalTable(DataTable table)
        {
            return table.Header.Any(h => PropertyColumnNames.Contains(h, StringComparer.OrdinalIgnoreCase));
        }
    }
}