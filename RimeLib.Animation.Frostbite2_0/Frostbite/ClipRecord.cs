using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Types;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// Copies a clip between the record of a bank and its class, by field name. The clip records of Frostbite 2 and 2013.2 have
    /// the same fields, so this reads both.
    /// </summary>
    public static class ClipRecord
    {
        public static ant.AnimationAsset Read(Instance p_Record)
        {
            var s_Class = typeof(ant.AnimationAsset).Assembly.GetType($"ant.{p_Record.Layout.Name}");

            if (s_Class?.BaseType != typeof(ant.AnimationAsset))
                throw new InvalidDataException($"{p_Record.Layout.Name} is not a clip.");

            return (ant.AnimationAsset)Read(p_Record, s_Class);
        }

        /// <summary>Stores the fields of a clip in its record. The ids and the name of the record stay.</summary>
        public static void Write(AntObject p_Object, Instance p_Record)
        {
            foreach (var (s_Property, s_Owner) in Fields(p_Object.GetType(), p_Record))
                s_Owner[s_Property.Name] = ToRecord(s_Property.GetValue(p_Object), s_Owner, s_Property.Name);
        }

        private static AntObject Read(Instance p_Record, Type p_Class)
        {
            var s_Object = (AntObject)Activator.CreateInstance(p_Class)!;

            if (p_Record.Has("__guid"))
                s_Object.InstanceId = ToAntGuid((Guid)p_Record["__guid"]!);

            if (p_Record.Has("__name"))
                s_Object.ObjectName = p_Record["__name"] as string ?? "";

            foreach (var (s_Property, s_Owner) in Fields(p_Class, p_Record))
            {
                var s_Value = s_Owner[s_Property.Name];

                if (s_Property.GetValue(s_Object) is IdRefBase s_Reference)
                    s_Reference.ReferenceId = ToAntGuid((Guid)s_Value!);
                else
                    s_Property.SetValue(s_Object, FromRecord(s_Value, s_Property.PropertyType));
            }

            return s_Object;
        }

        /// <summary>The fields of a class with the record that holds each, which is the record itself or its base record.</summary>
        private static IEnumerable<(PropertyInfo Property, Instance Owner)> Fields(Type p_Class, Instance p_Record)
        {
            var s_Base = p_Record.Has("__base") ? p_Record["__base"] as Instance : null;

            foreach (var s_Property in p_Class.GetProperties().Where(p_Property => p_Property.DeclaringType != typeof(AntObject)))
            {
                var s_Owner = p_Record.Has(s_Property.Name) ? p_Record : s_Base;

                if (s_Owner == null || !s_Owner.Has(s_Property.Name))
                    throw new InvalidDataException($"{p_Record.Layout.Name} has no field {s_Property.Name}.");

                yield return (s_Property, s_Owner);
            }
        }

        private static object? FromRecord(object? p_Value, Type p_Type)
        {
            if (p_Value is List<object?> s_Items)
            {
                var s_List = (IList)Activator.CreateInstance(p_Type)!;

                foreach (var s_Item in s_Items)
                    s_List.Add(FromRecord(s_Item, p_Type.GetGenericArguments()[0]));

                return s_List;
            }

            return p_Value is Instance s_Struct ? Read(s_Struct, p_Type) : Convert.ChangeType(p_Value, p_Type);
        }

        private static object? ToRecord(object? p_Value, Instance p_Owner, string p_Field)
        {
            switch (p_Value)
            {
                case IdRefBase s_Reference:
                    return new Guid(s_Reference.ReferenceId.Value);

                // The banks store a true bool with every bit set.
                case bool s_Bool:
                    return s_Bool ? byte.MaxValue : (byte)0;

                case IList s_List:
                {
                    var s_Layout = p_Owner.Layout.Fields[p_Owner.IndexOf(p_Field)].Layout!;

                    return s_List.Cast<object?>().Select(p_Item =>
                    {
                        if (p_Item is not AntObject s_Struct)
                            return p_Item;

                        var s_Record = Instance.Create(s_Layout, false);
                        Write(s_Struct, s_Record);
                        return s_Record;
                    }).ToList();
                }

                default:
                    return p_Value;
            }
        }

        private static AntGuid ToAntGuid(Guid p_Guid) => new() { Value = p_Guid.ToByteArray() };
    }
}
