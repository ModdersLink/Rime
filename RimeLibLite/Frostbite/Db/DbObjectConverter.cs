using RimeLib.Frostbite.Core;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using RimeLib.Extensions;
using RimeLib.IO;

namespace RimeLib.Frostbite.Db
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
    public sealed class DbObjectAttribute : Attribute
    {
        // This attribute does nothing else other than specify that this class is eligible for serialization to/from DbObject.
    }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class DbObjectFieldAttribute : Attribute
    {
        public string FieldName { get; set; }

        /// <summary>
        /// When a field is of type `long`, this specifies whether it 
        /// should be encoded as a variable length integer or not.
        /// </summary>
        public bool VariableLength { get; set; }

        /// <summary>
        /// The default value of the field, if one is not provided.
        /// </summary>
        public object? DefaultValue { get; set; }

        public DbObjectFieldAttribute(string p_FieldName)
        {
            FieldName = p_FieldName;
        }
    }

    [DbObject]
    public abstract class DbObjectSerializable
    {
    }

    public class DbObjectConverter
    {
        /// <summary>
        /// The reflection facts FromDbObject/ToDbObject need about one [DbObjectField] property,
        /// worked out once per property: every bundle entry goes through here.
        /// </summary>
        private sealed class DbFieldInfo
        {
            public PropertyInfo Property { get; }
            public DbObjectFieldAttribute Attribute { get; }
            public bool IsNullable { get; }
            public bool IsArray { get; }

            /// <summary>Compiled, as PropertyInfo.SetValue is slow for the many entries of a bundle's list.</summary>
            public Action<object, object?> SetValue { get; }

            public DbFieldInfo(PropertyInfo p_Property, DbObjectFieldAttribute p_Attribute)
            {
                Property = p_Property;
                Attribute = p_Attribute;
                IsNullable = p_Property.IsNullable();
                IsArray = p_Property.PropertyType.IsArray;
                SetValue = CompileSetter(p_Property);
            }

            private static Action<object, object?> CompileSetter(PropertyInfo p_Property)
            {
                var s_Object = Expression.Parameter(typeof(object));
                var s_Value = Expression.Parameter(typeof(object));

                var s_Assign = Expression.Assign(
                    Expression.Property(Expression.Convert(s_Object, p_Property.DeclaringType!), p_Property),
                    Expression.Convert(s_Value, p_Property.PropertyType));

                return Expression.Lambda<Action<object, object?>>(s_Assign, s_Object, s_Value).Compile();
            }
        }

        private sealed class DbTypeInfo
        {
            public bool IsDbObject { get; }
            public DbFieldInfo[] Fields { get; }
            public Func<object>? Create { get; }

            public DbTypeInfo(Type p_Type)
            {
                IsDbObject = p_Type.GetCustomAttributes(typeof(DbObjectAttribute), true).Length > 0;

                var s_Fields = new List<DbFieldInfo>();
                foreach (var s_Property in p_Type.GetProperties())
                {
                    var s_Attributes = s_Property.GetCustomAttributes(typeof(DbObjectFieldAttribute), true);
                    if (s_Attributes.Length > 0)
                        s_Fields.Add(new DbFieldInfo(s_Property, (DbObjectFieldAttribute) s_Attributes[0]));
                }
                Fields = s_Fields.ToArray();

                if (!p_Type.IsAbstract && p_Type.GetConstructor(Type.EmptyTypes) != null)
                    Create = Expression.Lambda<Func<object>>(Expression.Convert(Expression.New(p_Type), typeof(object))).Compile();
            }
        }

        private static readonly ConcurrentDictionary<Type, DbTypeInfo> s_TypeInfos = new();

        private static DbTypeInfo GetTypeInfo(Type p_Type) => s_TypeInfos.GetOrAdd(p_Type, p_Key => new DbTypeInfo(p_Key));

        /// <summary>
        /// Converts a managed object to a DbObject.
        /// </summary>
        /// <typeparam name="T">The type of the object to convert. Must derive from DbObjectSerializable.</typeparam>
        /// <param name="p_Object">The object to convert</param>
        /// <returns>The converted DbObject</returns>
        public static DbObject ToDbObject<T>(T p_Object) where T : DbObjectSerializable
        {
            // Check if we have the DbObject attribute.
            var s_TypeInfo = GetTypeInfo(p_Object.GetType());

            if (!s_TypeInfo.IsDbObject)
                throw new ArgumentException("Provided object does not inherit from DbObjectSerializable.");

            var s_Object = new DbObject();

            // Map out all the fields that have the DbObjectField attribute.
            foreach (var s_Field in s_TypeInfo.Fields)
            {
                var s_Value = s_Field.Property.GetValue(p_Object);

                if (s_Value != null)
                    s_Object.AddElement(ConvertObject(s_Value, s_Field.Attribute.FieldName, s_Field.Attribute.VariableLength));
            }

            return s_Object;
        }

        /// <summary>
        /// Converts a DbObject to a managed object.
        /// </summary>
        /// <typeparam name="T">The type of the object to convert. Must derive from DbObjectSerializable.</typeparam>
        /// <param name="p_Object">The DbObject to convert</param>
        /// <returns>The converted managed object</returns>
        public static T FromDbObject<T>(DbObject p_Object) where T : DbObjectSerializable, new()
        {
            return (T) FromDbObject(typeof(T), p_Object, nameof(T));
        }

        private static object FromDbObject(Type s_Type, DbObject p_Object, string p_ParamName = "p_Type")
        {
            var s_TypeInfo = GetTypeInfo(s_Type);

            // Create our managed object and map fields to it.
            var s_ManagedObject = CreateObject(s_Type, s_TypeInfo, p_ParamName);

            foreach (var s_Field in s_TypeInfo.Fields)
            {
                if (p_Object.TryGetElement(s_Field.Attribute.FieldName, out var s_Element))
                    s_Field.SetValue(s_ManagedObject, ConvertField(s_Element, s_Field.Property.PropertyType, s_Field.IsNullable));
                else
                    SetMissingField(s_Field, s_ManagedObject);
            }

            return s_ManagedObject;
        }

        private static object CreateObject(Type p_Type, DbTypeInfo p_TypeInfo, string p_ParamName)
        {
            if (!p_TypeInfo.IsDbObject)
                throw new ArgumentException("Provided object does not inherit from DbObjectSerializable.", p_ParamName);

            return p_TypeInfo.Create != null ? p_TypeInfo.Create() : Activator.CreateInstance(p_Type)!;
        }

        private static void SetMissingField(DbFieldInfo p_Field, object p_ManagedObject)
        {
            // If the property is an array we can just ignore it.
            if (p_Field.IsArray)
                return;

            if (p_Field.IsNullable)
            {
                p_Field.SetValue(p_ManagedObject, null);
                return;
            }

            // If we don't have a default value then throw an exception.
            if (p_Field.Attribute.DefaultValue == null)
                throw new Exception($"Could not find expected field '{p_Field.Attribute.FieldName}' for property '{p_Field.Property.Name}' in DbObject.");

            p_Field.SetValue(p_ManagedObject, p_Field.Attribute.DefaultValue);
        }

        /// <summary>
        /// Reads the object that the rest of the reader holds, or the one object in it, straight into a managed object,
        /// without a DbObject for each entry of a list.
        /// </summary>
        public static T FromDbObjectReader<T>(RimeReader p_Reader) where T : DbObjectSerializable, new() =>
            FromDbObjectReader<T>(p_Reader, p_Reader.Length - p_Reader.Position);

        /// <inheritdoc cref="FromDbObjectReader{T}(RimeReader)"/>
        public static T FromDbObjectReader<T>(RimeReader p_Reader, long p_Length) where T : DbObjectSerializable, new()
        {
            using var s_Reader = new RimeReader(new MemoryStream(p_Reader.ReadBytes((int) p_Length)));

            if (DbObjectElement.ReadHeader(s_Reader, out _) != DbObjectType.Object)
            {
                s_Reader.Seek(0, SeekOrigin.Begin);
                return (T) ReadObject(typeof(T), s_Reader, p_Length);
            }

            var s_Object = (T) ReadObject(typeof(T), s_Reader, ReadEnd(s_Reader));

            if (s_Reader.Position < p_Length && DbObjectElement.ReadHeader(s_Reader, out _) != DbObjectType.Eoo)
                throw new Exception("The parsed DbObject has more than one embedded element.");

            return s_Object;
        }

        private static long ReadEnd(RimeReader p_Reader)
        {
            var s_Size = (int) p_Reader.Decode7Bit(out _);
            return p_Reader.Position + s_Size;
        }

        private static object ReadObject(Type p_Type, RimeReader p_Reader, long p_End)
        {
            var s_TypeInfo = GetTypeInfo(p_Type);
            var s_ManagedObject = CreateObject(p_Type, s_TypeInfo, nameof(p_Type));
            var s_Fields = s_TypeInfo.Fields;
            Span<bool> s_Found = stackalloc bool[s_Fields.Length];

            while (p_Reader.Position < p_End)
            {
                var s_ElementType = DbObjectElement.ReadHeader(p_Reader, out var s_Name);

                if (s_ElementType == DbObjectType.Eoo)
                    break;

                // The first element with a name counts, as in DbObject.TryGetElement.
                var s_Index = FindField(s_Fields, s_Name);

                if (s_Index == -1 || s_Found[s_Index])
                {
                    new DbObjectElement().DeserializeValue(p_Reader, s_ElementType, s_Name);
                    continue;
                }

                s_Found[s_Index] = true;
                s_Fields[s_Index].SetValue(s_ManagedObject, ReadValue(p_Reader, s_ElementType, s_Fields[s_Index].Property.PropertyType, s_Fields[s_Index].IsNullable));
            }

            p_Reader.Seek(p_End, SeekOrigin.Begin);

            for (var i = 0; i < s_Fields.Length; ++i)
            {
                if (!s_Found[i])
                    SetMissingField(s_Fields[i], s_ManagedObject);
            }

            return s_ManagedObject;
        }

        private static int FindField(DbFieldInfo[] p_Fields, string p_Name)
        {
            for (var i = 0; i < p_Fields.Length; ++i)
            {
                if (string.Equals(p_Fields[i].Attribute.FieldName, p_Name, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }

        private static object? ReadValue(RimeReader p_Reader, DbObjectType p_ElementType, Type p_Type, bool p_IsNullable)
        {
            if (p_ElementType == DbObjectType.Object && typeof(DbObjectSerializable).IsAssignableFrom(p_Type))
                return ReadObject(p_Type, p_Reader, ReadEnd(p_Reader));

            if (p_ElementType == DbObjectType.Array && p_Type.IsArray && p_Type != typeof(byte[]))
                return ReadArray(p_Type.GetElementType()!, p_IsNullable, p_Reader, ReadEnd(p_Reader));

            var s_Element = new DbObjectElement();
            s_Element.DeserializeValue(p_Reader, p_ElementType, "");
            return ConvertField(s_Element, p_Type, p_IsNullable);
        }

        private static Array ReadArray(Type p_ItemType, bool p_IsNullable, RimeReader p_Reader, long p_End)
        {
            var s_Items = new List<object?>();

            while (p_Reader.Position < p_End)
            {
                var s_ElementType = DbObjectElement.ReadHeader(p_Reader, out _);

                if (s_ElementType == DbObjectType.Eoo)
                    break;

                s_Items.Add(ReadValue(p_Reader, s_ElementType, p_ItemType, p_IsNullable));
            }

            p_Reader.Seek(p_End, SeekOrigin.Begin);

            var s_Array = Array.CreateInstance(p_ItemType, s_Items.Count);

            for (var i = 0; i < s_Items.Count; ++i)
                s_Array.SetValue(s_Items[i], i);

            return s_Array;
        }

        public static bool ToDbObjectWriter<T>(T p_Object, RimeWriter p_Writer) where T : DbObjectSerializable
        {
            // Create the DbObject.
            var s_ContainedDbObject = ToDbObject(p_Object);

            // Create a wrapping DbObject because that's how things are I guess.
            var s_DbObject = new DbObject();

            // Add the actual dbobject to it.
            s_DbObject.AddElement(new DbObjectElement("", s_ContainedDbObject, false));

            // And now serialize!
            return s_DbObject.Serialize(p_Writer);
        }

        public static bool ToDbObjectBytes<T>(T p_Object, out byte[] p_Data) where T : DbObjectSerializable
        {
            // Create the DbObject.
            var s_ContainedDbObject = ToDbObject(p_Object);

            // Create a wrapping DbObject because that's how things are I guess.
            var s_DbObject = new DbObject();

            // Add the actual dbobject to it.
            s_DbObject.AddElement(new DbObjectElement("", s_ContainedDbObject, false));

            // And now serialize!
            return s_DbObject.Serialize(out p_Data);
        }

        private static void EnsureElementType(DbObjectElement p_Element, params ReadOnlySpan<DbObjectType> p_ExpectedTypes)
        {
            if (!p_ExpectedTypes.Contains(p_Element.Type))
                throw new Exception($"Tried deserializing DbObject element of type '{p_Element.Type}' when we were expecting '{string.Join(", ", p_ExpectedTypes.ToArray())}'.");
        }

        private static object? ConvertField(DbObjectElement p_Element, Type s_FieldType, bool p_IsNullable)
        {
            // Check if we need to return null.
            if (p_IsNullable && p_Element.Type == DbObjectType.Null)
                return null;

            if (!p_IsNullable && p_Element.Type == DbObjectType.Null)
                throw new Exception("Received null DbObject element for non-nullable field.");

            // If this is an array then we need to handle it separately.
            if (s_FieldType.IsArray)
            {
                // Handle byte arrays separately from all other arrays.
                if (s_FieldType == typeof(byte[]))
                {
                    // Ensure the element is of the right type.
                    EnsureElementType(p_Element, DbObjectType.Blob);
                    return p_Element.Value;
                }

                // Ensure the element is of the right type.
                EnsureElementType(p_Element, DbObjectType.Array);

                var s_ArrayItemType = s_FieldType.GetElementType();
                if (s_ArrayItemType == null)
                    throw new NullReferenceException(nameof(s_ArrayItemType));

                var s_DbArray = (DbObject) p_Element.Value;

                // Create our array.
                var s_Array = Array.CreateInstance(s_ArrayItemType, s_DbArray.Count);

                // Convert every object and assign it to the array.
                for (var i = 0; i < s_DbArray.Count; ++i)
                {
                    var s_Element = s_DbArray[i];
                    s_Array.SetValue(ConvertField(s_Element, s_ArrayItemType, p_IsNullable), i);
                }

                return s_Array;
            }

            // If this property derives from DbObjectSerializable then handle it separately.
            if (typeof(DbObjectSerializable).IsAssignableFrom(s_FieldType))
            {
                // Ensure the element is of the right type.
                EnsureElementType(p_Element, DbObjectType.Object);

                // Convert with the property type (cached).
                return FromDbObject(s_FieldType, (DbObject) p_Element.Value);
            }

            // Handle primitive types.
            if (s_FieldType == typeof(string))
            {
                EnsureElementType(p_Element, DbObjectType.String);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(bool) || s_FieldType == typeof(bool?))
            {
                EnsureElementType(p_Element, DbObjectType.Bool);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(int) || s_FieldType == typeof(int?))
            {
                EnsureElementType(p_Element, DbObjectType.Integer);
                return p_Element.Value;
            }
            if (s_FieldType == typeof(uint) || s_FieldType == typeof(uint?))
            {
                EnsureElementType(p_Element, DbObjectType.Integer);
                return (uint)(int)p_Element.Value;
            }


            if (s_FieldType == typeof(long) || s_FieldType == typeof(long?))
            {
                EnsureElementType(p_Element, DbObjectType.Integer, DbObjectType.Long, DbObjectType.VarInt);

                if (p_Element.Value == null)
                    return null;

                return Convert.ToInt64(p_Element.Value);
            }
            if (s_FieldType == typeof(ulong) || s_FieldType == typeof(ulong?))
            {
                EnsureElementType(p_Element, DbObjectType.Integer, DbObjectType.Long, DbObjectType.VarInt);

                if (p_Element.Value == null)
                    return null;

                return Convert.ToUInt64(p_Element.Value);
            }

            if (s_FieldType == typeof(float) || s_FieldType == typeof(float?))
            {
                EnsureElementType(p_Element, DbObjectType.Float);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(double) || s_FieldType == typeof(double?))
            {
                EnsureElementType(p_Element, DbObjectType.Double);
                return p_Element.Value;
            }

            // Handle all other core types.
            if (s_FieldType == typeof(ObjectId))
            {
                EnsureElementType(p_Element, DbObjectType.ObjectId);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(DbObjectTimestamp))
            {
                EnsureElementType(p_Element, DbObjectType.Timestamp);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(RecordId))
            {
                EnsureElementType(p_Element, DbObjectType.RecordId);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(GUID))
            {
                EnsureElementType(p_Element, DbObjectType.Guid);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(Sha1))
            {
                EnsureElementType(p_Element, DbObjectType.Sha1);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(DbObjectTimespan))
            {
                EnsureElementType(p_Element, DbObjectType.Timespan);
                return p_Element.Value;
            }

            if (s_FieldType == typeof(DbObject))
            {
                EnsureElementType(p_Element, DbObjectType.Object, DbObjectType.Array);
                return p_Element.Value;
            }

            throw new Exception("Tried mapping DbObject field into an unsupported property type.");
        }

        private static DbObjectElement ConvertObject(object p_Object, string p_FieldName = "", bool p_VariableLength = false)
        {
            // Handle null values appropriately.
            if (p_Object == null)
                return new DbObjectElement(p_FieldName);

            var s_Type = p_Object.GetType();

            // TODO: Add support for collection types?
            // Handle array types.
            if (s_Type.IsArray)
            {
                // Handle byte arrays separately.
                if (s_Type == typeof(byte[]))
                    return new DbObjectElement(p_FieldName, (byte[]) p_Object);

                var s_Object = new DbObject();
                var s_Items = (IEnumerable) p_Object;

                // Create and add the items of the array.
                foreach (var s_Item in s_Items)
                    s_Object.AddElement(ConvertObject(s_Item, "", p_VariableLength));

                return new DbObjectElement(p_FieldName, s_Object, true);
            }

            // Handle DbObjectSerializable types.
            if (typeof(DbObjectSerializable).IsAssignableFrom(s_Type))
                return new DbObjectElement(p_FieldName, ToDbObject((DbObjectSerializable) p_Object), false);

            // Handle primitive types.
            if (s_Type == typeof(string))
                return new DbObjectElement(p_FieldName, (string) p_Object);

            if (s_Type == typeof(bool) || s_Type == typeof(bool?))
                return new DbObjectElement(p_FieldName, (bool) p_Object);

            if (s_Type == typeof(int) || s_Type == typeof(int?))
                return new DbObjectElement(p_FieldName, (int) p_Object);

            // A uint field (chunk ranges and logical offsets) is stored as the 32-bit integer it is read from.
            if (s_Type == typeof(uint) || s_Type == typeof(uint?))
                return new DbObjectElement(p_FieldName, unchecked((int)(uint) p_Object));

            if (s_Type == typeof(long) || s_Type == typeof(long?))
                return new DbObjectElement(p_FieldName, (long) p_Object, p_VariableLength);
            if (s_Type == typeof(ulong) || s_Type == typeof(ulong?))
                return new DbObjectElement(p_FieldName, (long) p_Object, p_VariableLength);
            if (s_Type == typeof(float) || s_Type == typeof(float?))
                return new DbObjectElement(p_FieldName, (float) p_Object);

            if (s_Type == typeof(double) || s_Type == typeof(double?))
                return new DbObjectElement(p_FieldName, (double) p_Object);

            // Handle all other core types.
            if (s_Type == typeof(ObjectId))
                return new DbObjectElement(p_FieldName, (ObjectId) p_Object);

            if (s_Type == typeof(DbObjectTimestamp))
                return new DbObjectElement(p_FieldName, (DbObjectTimestamp) p_Object);

            if (s_Type == typeof(RecordId))
                return new DbObjectElement(p_FieldName, (RecordId) p_Object);
            
            if (s_Type == typeof(GUID))
                return new DbObjectElement(p_FieldName, (GUID) p_Object);
            
            if (s_Type == typeof(Sha1))
                return new DbObjectElement(p_FieldName, (Sha1) p_Object);
            
            if (s_Type == typeof(DbObjectTimespan))
                return new DbObjectElement(p_FieldName, (DbObjectTimespan) p_Object);

            throw new ArgumentException("Tried converting an unsupported object type.");
        }
    }
}
