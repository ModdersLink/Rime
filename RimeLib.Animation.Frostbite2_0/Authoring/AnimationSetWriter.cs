using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Reflection;
using RimeLib.Animation.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>Makes the objects of an AnimationSet bank. They refer to each other by local keys.</summary>
public abstract class AnimationSetWriter
{
    /// <summary>The engine's AntPackagingType for an AnimationSet bank.</summary>
    internal const uint PackagingType = 3;

    protected readonly Dictionary<string, LayoutHeader> m_Layouts = AntLayouts.Create();
    protected readonly HashSet<LayoutHeader> m_Used = [];
    protected readonly List<Instance> m_Objects = [];

    protected virtual Instance Record(string p_Type)
    {
        var s_Layout = m_Layouts[p_Type];
        m_Used.Add(s_Layout);
        return Instance.Create(s_Layout, s_Layout.MinSlot < 0);
    }

    protected Instance Add(string p_Type, string p_Name = "", string? p_Base = null)
    {
        var s_Asset = Record(p_Type);
        m_Objects.Add(s_Asset);
        s_Asset["__guid"] = LocalKey(m_Objects.Count);
        s_Asset["__name"] = p_Name;
        if (p_Base != null)
            s_Asset["__base"] = Record(p_Base);
        return s_Asset;
    }

    /// <summary>The key of the bank's object with this number. Local keys start at one. EBX selectors use the zero-based object position.</summary>
    protected static Guid LocalKey(int p_Number) => new(p_Number, 0, 0, new byte[8]);

    protected static Guid Key(Instance p_Asset) => (Guid)p_Asset["__guid"]!;
    protected static List<object?> Items(Instance p_Asset, string p_Field) => (List<object?>)p_Asset[p_Field]!;

    /// <summary>Sets the slot of each channel of a ChannelToDofAsset. A target with more than 256 slots needs two bytes for each.</summary>
    protected static void SetSlots(Instance p_Map, IEnumerable<int> p_Slots, int p_TargetSlots)
    {
        var s_Indices = Items(p_Map, "IndexData");
        var s_Wide = p_TargetSlots > 256;
        p_Map["StorageType"] = s_Wide ? 2u : 1u;
        foreach (var s_Slot in p_Slots)
        {
            if (s_Wide)
                s_Indices.Add((byte)(s_Slot >> 8));
            s_Indices.Add((byte)s_Slot);
        }
    }

    protected byte[] Serialize()
    {
        var s_Bank = new AnimationSetBank
        {
            PackagingType = PackagingType,
            Archive = new Archive { Objects = m_Objects, Reflection = Reflection.Gather(m_Used) }
        };
        if (!s_Bank.Serialize(out var s_Data))
            throw new InvalidDataException("Animation bank serialization failed.");
        return s_Data;
    }
}
