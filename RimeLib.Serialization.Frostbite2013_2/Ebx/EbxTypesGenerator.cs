using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization.Generation;
using System;
using System.Collections.Generic;
using System.Text;
using FbFieldType = RimeLib.Frostbite.Core.FieldType;
using GenFieldType = RimeLib.Serialization.Generation.FieldType;

namespace RimeLib.Serialization.Frostbite2013_2.Ebx
{
    public class EbxTypesGenerator : IEbxTypesGenerator
    {
        // Hold our classes
        private List<ClassType> m_Classes = [];

        // Hold our enums
        private List<EnumType> m_Enums = [];

        // Previously seen types we can skip
        private readonly HashSet<string> m_SeenTypes = [];

        // Guards m_SeenTypes, m_Classes and m_Enums.
        private readonly Lock m_Lock = new();

        public EngineType[] GetSupportedEngines()
        {
            return [
                EngineType.Frostbite2013_2
            ];
        }

        public void ParseEbx(string p_Name, IMountedObject p_EbxVariant)
        {
            var (s_TypeDescriptors, s_FieldDescriptors) = ReadDescriptors(p_EbxVariant.FirstVariant);

            foreach (var s_Type in s_TypeDescriptors)
                ParseType(s_Type, s_TypeDescriptors, s_FieldDescriptors);
        }

        public Game ParseGame(string p_GameName)
        {
            return new Game
            {
                Name = p_GameName,
                EngineType = EngineType.Frostbite2013_2,
                Classes = m_Classes,
                Enums = m_Enums,
            };
        }

        /// <summary>
        /// Parses the ebx type
        /// </summary>
        /// <param name="p_Type">Ebx type descriptor</param>
        /// <param name="p_Types">List of ebx type descriptors</param>
        /// <param name="p_Fields">List of ebx field descriptors</param>
        private void ParseType(TypeDescriptor p_Type, IReadOnlyList<TypeDescriptor> p_Types, IReadOnlyList<FieldDescriptor> p_Fields)
        {
            // This probably should error
            if (string.IsNullOrEmpty(p_Type.Name))
                return;

            // Arrays are folded into the fields that use them; primitives need no declaration.
            var s_Kind = p_Type.Flags.Type;
            if (s_Kind != FbFieldType.Enum && s_Kind != FbFieldType.Class && s_Kind != FbFieldType.ValueType)
                return;

            lock (m_Lock)
            {
                if (!m_SeenTypes.Add(p_Type.Name))
                    return;
            }

            if (s_Kind == FbFieldType.Enum)
            {
                var s_Enum = CreateEnum(p_Type, p_Fields);

                lock (m_Lock)
                    m_Enums.Add(s_Enum);
            }
            else
            {
                var s_Class = CreateClass(p_Type, p_Types, p_Fields);

                lock (m_Lock)
                    m_Classes.Add(s_Class);
            }
        }

        private static EnumType CreateEnum(TypeDescriptor p_Type, IReadOnlyList<FieldDescriptor> p_Fields)
        {
            var s_Enum = new EnumType { Name = p_Type.Name };

            // An enum's field descriptors are its members: the offset holds the member's value.
            foreach (var s_Member in GetFields(p_Type, p_Fields))
                s_Enum.Values.Add(new EnumValue { Name = s_Member.Name, Value = s_Member.Offset });

            return s_Enum;
        }

        private static ClassType CreateClass(TypeDescriptor p_Type, IReadOnlyList<TypeDescriptor> p_Types, IReadOnlyList<FieldDescriptor> p_Fields)
        {
            var s_Class = new ClassType
            {
                Name = p_Type.Name,
                Alignment = p_Type.Alignment,
                Size = p_Type.Size,
                Flags = GetFlags(p_Type.Flags, true),
            };

            foreach (var s_Field in GetFields(p_Type, p_Fields))
            {
                // A void field stands in for the base class's layout at that offset.
                if (s_Field.Flags.Type == FbFieldType.Void)
                {
                    s_Class.Base = GetTypeName(s_Field, p_Types);
                    continue;
                }

                var s_IsArray = s_Field.Flags.Type == FbFieldType.Array;

                s_Class.Fields.Add(new GenFieldType
                {
                    Name = s_Field.Name,
                    Type = s_IsArray ? GetArrayElementTypeName(s_Field, p_Types, p_Fields) : GetTypeName(s_Field, p_Types),
                    Array = s_IsArray,
                    Offset = s_Field.Offset,
                    Flags = GetFlags(s_Field.Flags, false),
                });
            }

            return s_Class;
        }

        private static IEnumerable<FieldDescriptor> GetFields(TypeDescriptor p_Type, IReadOnlyList<FieldDescriptor> p_Fields)
        {
            var s_First = (int)p_Type.LayoutDescriptor;

            for (var i = 0; i < p_Type.FieldCount; ++i)
            {
                var s_Index = s_First + i;

                if (s_Index < 0 || s_Index >= p_Fields.Count)
                    throw new Exception($"Type '{p_Type.Name}' points to field descriptor {s_Index}, but the partition has only {p_Fields.Count}.");

                yield return p_Fields[s_Index];
            }
        }

        /// <summary>
        /// The name of a field's type. Bases, structs, arrays, enums and class references always point at their
        /// type descriptor; primitives (and anything else) store index 0, which is just the partition's first
        /// type (DataContainer), so they are named by their field type code unless they point elsewhere.
        /// </summary>
        private static string GetTypeName(FieldDescriptor p_Field, IReadOnlyList<TypeDescriptor> p_Types)
        {
            var s_Code = p_Field.Flags.Type;
            var s_PointsAtType = s_Code is FbFieldType.Void or FbFieldType.ValueType or FbFieldType.Array or FbFieldType.Enum or FbFieldType.Class
                                 || p_Field.FieldType != 0;

            // An enum array's member stores index 0 instead of its enum: all that is known is the enum's 32-bit storage.
            if (s_Code == FbFieldType.Enum && p_Field.FieldType == 0)
                return nameof(FbFieldType.Int32);

            if (s_PointsAtType && p_Field.FieldType < p_Types.Count && !string.IsNullOrEmpty(p_Types[p_Field.FieldType].Name))
                return p_Types[p_Field.FieldType].Name;

            return s_Code.ToString();
        }

        /// <summary>
        /// An array field points to the array's type descriptor, whose single member points to the element type.
        /// </summary>
        private static string GetArrayElementTypeName(FieldDescriptor p_Field, IReadOnlyList<TypeDescriptor> p_Types, IReadOnlyList<FieldDescriptor> p_Fields)
        {
            if (p_Field.FieldType >= p_Types.Count)
                throw new Exception($"Array field '{p_Field.Name}' points to type descriptor {p_Field.FieldType}, but the partition has only {p_Types.Count}.");

            var s_ArrayType = p_Types[p_Field.FieldType];

            foreach (var s_Element in GetFields(s_ArrayType, p_Fields))
                return GetTypeName(s_Element, p_Types);

            throw new Exception($"Array type '{s_ArrayType.Name}' has no element descriptor.");
        }

        private static List<string> GetFlags(MemberInfoFlags p_Flags, bool p_IncludeCategory)
        {
            var s_Flags = new List<string>();

            if (p_IncludeCategory)
                s_Flags.Add(p_Flags.Category.ToString());

            if (p_Flags.Metadata)
                s_Flags.Add(nameof(MemberInfoFlags.Metadata));
            if (p_Flags.Homogeneous)
                s_Flags.Add(nameof(MemberInfoFlags.Homogeneous));
            if (p_Flags.AlwaysPersist)
                s_Flags.Add(nameof(MemberInfoFlags.AlwaysPersist));
            if (p_Flags.Exposed)
                s_Flags.Add(nameof(MemberInfoFlags.Exposed));
            if (p_Flags.LayoutImmutable)
                s_Flags.Add(nameof(MemberInfoFlags.LayoutImmutable));
            if (p_Flags.Blittable)
                s_Flags.Add(nameof(MemberInfoFlags.Blittable));

            return s_Flags;
        }

        /// <summary>
        /// Reads the partition's type and field descriptor tables only, never its instance payloads:
        /// the header, then the metadata block it sizes, read whole into memory.
        /// </summary>
        private static (List<TypeDescriptor> Types, List<FieldDescriptor> Fields) ReadDescriptors(IObjectVariant p_Variant)
        {
            byte[] s_Metadata;
            Endianness s_Endianness;

            using (var s_Source = p_Variant.GetReader())
            {
                var s_Magic = s_Source.ReadBytes(4);
                s_Source.Seek(-4, SeekOrigin.Current);

                if (IsLittleEndian(s_Magic))
                    s_Endianness = Endianness.LittleEndian;
                else if (IsBigEndian(s_Magic))
                    s_Endianness = Endianness.BigEndian;
                else
                    throw new Exception("The supplied file has an invalid magic header.");

                var s_HeaderReader = new RimeReader(s_Source, s_Endianness, false);
                var s_Header = new StreamingPartitionHeader(s_HeaderReader);

                s_HeaderReader.Seek(0, SeekOrigin.Begin);
                s_Metadata = s_HeaderReader.ReadBytes((int)s_Header.MetaSize);
            }

            using var s_Reader = new RimeReader(new MemoryStream(s_Metadata), s_Endianness);

            var s_PartitionHeader = new StreamingPartitionHeader(s_Reader);

            // The 56-byte header is padded to the next 16 bytes before the import table.
            s_Reader.Align(16);
            s_Reader.Seek(s_PartitionHeader.ImportCount * ImportEntry.SizeOf, SeekOrigin.Current);

            var s_Strings = new Dictionary<uint, string>();
            foreach (var s_String in Encoding.UTF8.GetString(s_Reader.ReadBytes((int)s_PartitionHeader.TypeStringTableSize)).TrimEnd('\0').Split('\0'))
                s_Strings[Frostbite.Utils.HashQuick(s_String)] = s_String;

            var s_Fields = new List<FieldDescriptor>((int)s_PartitionHeader.FieldDescriptorCount);
            for (var i = 0; i < s_PartitionHeader.FieldDescriptorCount; ++i)
                s_Fields.Add(new FieldDescriptor(s_Reader, s_Strings));

            // Unlike Frostbite 2, type descriptors follow the field descriptors with no padding.
            var s_Types = new List<TypeDescriptor>((int)s_PartitionHeader.TypeDescriptorCount);
            for (var i = 0; i < s_PartitionHeader.TypeDescriptorCount; ++i)
                s_Types.Add(new TypeDescriptor(s_Reader, s_Strings));

            return (s_Types, s_Fields);
        }

        private static bool IsLittleEndian(byte[] p_Data)
        {
            return p_Data[0] == 0xCE &&
                   p_Data[1] == 0xD1 &&
                   p_Data[2] == 0xB2 &&
                   p_Data[3] == 0x0F;
        }

        private static bool IsBigEndian(byte[] p_Data)
        {
            return p_Data[3] == 0xCE &&
                   p_Data[2] == 0xD1 &&
                   p_Data[1] == 0xB2 &&
                   p_Data[0] == 0x0F;
        }
    }
}
