using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization;

/// <summary>
/// Deep copies of field values, so a command's old and new values aren't shared with the live objects:
/// structs (<see cref="EbxSerializable"/> classes), references and lists are copied; numbers, strings,
/// enums and GUIDs are kept. Instances (<see cref="DataContainerBase"/>) are never copied: lists of them
/// keep the same objects.
/// </summary>
public static class ValueCloner
{
    public static object? Clone(object? p_Value) => p_Value switch
    {
        null => null,
        string => p_Value,
        DataContainerBase => p_Value,
        CtrRefBase s_Ref => CloneRef(s_Ref),
        EbxSerializable s_Struct => CloneStruct(s_Struct),
        IList s_List => CloneList(s_List),
        _ => p_Value,
    };

    private static CtrRefBase CloneRef(CtrRefBase p_Ref)
    {
        var s_Copy = (CtrRefBase)Activator.CreateInstance(p_Ref.GetType())!;
        s_Copy.SetValue(p_Ref);
        return s_Copy;
    }

    private static EbxSerializable CloneStruct(EbxSerializable p_Struct)
    {
        var s_Copy = (EbxSerializable)Activator.CreateInstance(p_Struct.GetType())!;
        foreach (var s_Field in Fields(p_Struct.GetType()))
            s_Field.SetValue(s_Copy, Clone(s_Field.GetValue(p_Struct)));
        return s_Copy;
    }

    private static IList CloneList(IList p_List)
    {
        if (p_List is Array s_Array)
        {
            var s_Copy = Array.CreateInstance(s_Array.GetType().GetElementType()!, s_Array.Length);
            for (var i = 0; i < s_Array.Length; i++)
                s_Copy.SetValue(Clone(s_Array.GetValue(i)), i);
            return s_Copy;
        }

        var s_List = (IList)Activator.CreateInstance(p_List.GetType())!;
        foreach (var s_Item in p_List)
            s_List.Add(Clone(s_Item));
        return s_List;
    }

    /// <summary>Whether two values are equal field by field (structs, references and lists compared by content).</summary>
    public static bool ValueEquals(object? p_A, object? p_B)
    {
        if (ReferenceEquals(p_A, p_B))
            return true;
        if (p_A is null || p_B is null || p_A.GetType() != p_B.GetType())
            return false;

        switch (p_A)
        {
            case DataContainerBase:
                return false;
            case CtrRefBase s_Ref:
                return s_Ref.Equals(p_B);
            case EbxSerializable:
                return Fields(p_A.GetType()).All(p_F => ValueEquals(p_F.GetValue(p_A), p_F.GetValue(p_B)));
            case IList s_A when p_B is IList s_B:
                if (s_A.Count != s_B.Count)
                    return false;
                for (var i = 0; i < s_A.Count; i++)
                    if (!ValueEquals(s_A[i], s_B[i]))
                        return false;
                return true;
            default:
                return p_A.Equals(p_B);
        }
    }

    /// <summary>The EBX fields of a type (properties with <see cref="ContainerFieldAttribute"/>), base classes included.</summary>
    public static IReadOnlyList<PropertyInfo> Fields(Type p_Type) => s_Fields.GetOrAdd(p_Type, p_T =>
        p_T.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p_P => p_P.GetIndexParameters().Length == 0 && p_P.CanWrite && p_P.GetCustomAttribute<ContainerFieldAttribute>() is not null)
            .ToArray());

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, PropertyInfo[]> s_Fields = new();
}
