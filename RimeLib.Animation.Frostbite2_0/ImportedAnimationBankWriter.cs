using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Reflection;
using RimeLib.Animation.Frostbite;
using RimeLib.Animation.Frostbite2_0.Authoring;
using RimeLib.Frostbite;
using RimeLib.IO.Conversion;

namespace RimeLib.Animation.Frostbite2_0;

/// <summary>
/// Writes an AnimationSet bank another engine imported as a little-endian stream of Frostbite 2's layouts. An object
/// the source kept is copied into the layout of its name, which must have the same fields, its bools and empty
/// strings as Frostbite 2 stores them. A clip controller becomes a clip controller, a looping one a looping controller
/// over the whole clip from its first tick, the root controller update and feature the controller update and feature.
/// The clip and update init params Frostbite 2 refers to follow the bank's own objects, with the next free ids.
/// </summary>
public class ImportedAnimationBankWriter : IImportedAnimationBankWriter
{
    /// <summary>How Frostbite 2's banks store a true bool.</summary>
    private const byte c_True = 0xFF;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public byte[] Write(ImportedAnimationBank p_Bank, TextWriter p_Log)
    {
        var s_Objects = new Conversion(p_Bank, AntLayouts.Create(), p_Log).Run();

        var s_Target = new AnimationSetBank
        {
            PackagingType = AnimationBankWriter.PackagingType,
            Archive = new Archive
            {
                BigEndian = false,
                Reflection = Reflection.Gather(s_Objects.SelectMany(LayoutsOf)),
                Objects = s_Objects,
            },
        };

        if (!s_Target.Serialize(out var s_Data))
            throw new InvalidDataException("the bank writer refused");

        return s_Data;
    }

    /// <summary>The layouts of an instance and of everything in it.</summary>
    private static IEnumerable<LayoutHeader> LayoutsOf(Instance p_Instance)
    {
        yield return p_Instance.Layout;

        foreach (var s_Value in p_Instance.Values)
        {
            foreach (var s_Item in s_Value is List<object?> s_List ? s_List : [s_Value])
            {
                if (s_Item is not Instance s_Inner)
                    continue;

                foreach (var s_Layout in LayoutsOf(s_Inner))
                    yield return s_Layout;
            }
        }
    }

    private sealed class Conversion
    {
        private readonly ImportedAnimationBank m_Bank;
        private readonly Dictionary<string, LayoutHeader> m_Layouts;
        private readonly TextWriter m_Log;
        private readonly List<Instance> m_Added = new();
        private int m_NextId;

        public Conversion(ImportedAnimationBank p_Bank, Dictionary<string, LayoutHeader> p_Layouts, TextWriter p_Log)
        {
            m_Bank = p_Bank;
            m_Layouts = p_Layouts;
            m_Log = p_Log;
            m_NextId = p_Bank.Objects.Select(IdOf).OfType<Guid>().Select(LocalId).DefaultIfEmpty().Max() + 1;
        }

        private static Guid? IdOf(ImportedBankObject p_Object) => p_Object switch
        {
            BankController s_Controller => s_Controller.Id,
            SourceObject { Object: var s_Object } when s_Object.Has("__guid") => (Guid)s_Object["__guid"]!,
            _ => null,
        };

        /// <summary>The local id an AnimationSet bank gives an object, the first field of its guid.</summary>
        private static int LocalId(Guid p_Guid) => EndianBitConverter.Little.ToInt32(p_Guid.ToByteArray(), 0);

        private Guid NewId() => new(m_NextId++, 0, 0, new byte[8]);

        public List<Instance> Run()
        {
            var s_Objects = m_Bank.Objects.Select(Object).ToList();
            s_Objects.AddRange(m_Added);
            return s_Objects;
        }

        private Instance Object(ImportedBankObject p_Object) => p_Object switch
        {
            ClipController s_Clip => Clip(s_Clip),
            LoopingController s_Looping => Looping(s_Looping),
            ControllerUpdate s_Update => Update(s_Update),
            ControllerFeature s_Feature => Feature(s_Feature),
            SourceObject s_Source => Copy(s_Source.Object, Layout(s_Source.Object.Layout.Name), true),
            _ => throw new NotSupportedException($"Frostbite 2 has no layout for {p_Object.GetType().Name}"),
        };

        private LayoutHeader Layout(string p_Name) => m_Layouts.TryGetValue(p_Name, out var s_Layout)
            ? s_Layout
            : throw new NotSupportedException($"Frostbite 2 has no layout {p_Name}");

        private Instance New(string p_Layout, BankController p_Source)
        {
            var s_Instance = Instance.Create(Layout(p_Layout));
            s_Instance["__guid"] = p_Source.Id;
            s_Instance["__name"] = p_Source.Name;
            return s_Instance;
        }

        /// <summary>A controller's base, which keeps no tag collection.</summary>
        private Instance ControllerBase() => Instance.Create(Layout("ControllerAsset"));

        private Instance Clip(ClipController p_Source)
        {
            var s_Clip = New("ClipControllerAsset", p_Source);
            s_Clip["__base"] = ControllerBase();
            s_Clip["Target"] = p_Source.Target;
            s_Clip["Anim"] = p_Source.Anim;
            s_Clip["NumTicks"] = p_Source.Ticks;
            s_Clip["FPS"] = p_Source.Fps;
            s_Clip["FPSScale"] = p_Source.FpsScale;
            s_Clip["DeltaTrajectory"] = p_Source.DeltaTrajectory;
            s_Clip["Distance"] = p_Source.Distance;

            if (p_Source.TickOffset != 0 || p_Source.TrimOffset != 0)
                m_Log.WriteLine($"  {p_Source.Name}: a clip controller has no tick offset ({p_Source.TickOffset}) or trim ({p_Source.TrimOffset}); left out");

            return s_Clip;
        }

        private Instance Looping(LoopingController p_Source)
        {
            var s_InitParams = Instance.Create(Layout("ClipInitParam"));
            s_InitParams["__guid"] = NewId();
            m_Added.Add(s_InitParams);

            var s_Looping = New("LoopingControllerAsset", p_Source);
            s_Looping["__base"] = ControllerBase();
            s_Looping["SubjectControllerAsset"] = p_Source.Subject;
            s_Looping["SubjectInitParams"] = s_InitParams["__guid"];
            s_Looping["LoopEndTime"] = p_Source.LoopEnd;
            return s_Looping;
        }

        private Instance Update(ControllerUpdate p_Source)
        {
            var s_InitParams = Instance.Create(Layout("ControllerUpdateInitParamsAsset"));
            s_InitParams["__guid"] = NewId();
            s_InitParams["__name"] = "ControllerUpdateInitParams";
            m_Added.Add(s_InitParams);

            var s_Update = New("ControllerUpdate", p_Source);
            s_Update["InitParams"] = s_InitParams["__guid"];
            return s_Update;
        }

        private Instance Feature(ControllerFeature p_Source)
        {
            var s_Feature = New("ControllerFeatureAsset", p_Source);
            s_Feature["ControllerAsset"] = p_Source.Controller;
            s_Feature["ControllerInitParams"] = p_Source.InitParams;
            return s_Feature;
        }

        /// <summary>An instance in a layout of the same fields, value for value.</summary>
        private Instance Copy(Instance p_Source, LayoutHeader p_Layout, bool p_Object)
        {
            var s_Target = new Instance(p_Layout, p_Object ? new Data { LayoutHash = p_Layout.Hash } : null);

            if (p_Source.Layout.Fields.Length != p_Layout.Fields.Length || p_Source.Layout.DataSize != p_Layout.DataSize)
                throw new NotSupportedException($"{p_Layout.Name} is laid out differently in Frostbite 2");

            for (var i = 0; i < p_Layout.Fields.Length; i++)
            {
                var s_Field = p_Layout.Fields[i];
                var s_From = p_Source.Layout.Fields[i];

                if (s_From.Name != s_Field.Name || s_From.Offset != s_Field.Offset || s_From.Count != s_Field.Count
                    || s_From.Flags != s_Field.Flags || s_From.Layout?.Name != s_Field.Layout?.Name)
                    throw new NotSupportedException($"{p_Layout.Name}.{s_Field.Name} is laid out differently in Frostbite 2");

                s_Target.Values[i] = Value(s_Field, p_Source.Values[i]);
            }

            return s_Target;
        }

        private object? Value(EntryHeader p_Field, object? p_Value) => p_Value switch
        {
            List<object?> s_List => s_List.Select(p_Item => Element(p_Field, p_Item)).ToList(),
            _ => Element(p_Field, p_Value),
        };

        private object? Element(EntryHeader p_Field, object? p_Value) => p_Value switch
        {
            Instance { Header: not null } s_Object => Copy(s_Object, Layout(s_Object.Layout.Name), true),
            Instance s_Struct => Copy(s_Struct, p_Field.Layout!, false),
            byte s_Bool when (LayoutType)p_Field.LayoutHash == LayoutType.Bool => s_Bool != 0 ? c_True : (byte)0,
            string { Length: 0 } => null,
            _ => p_Value,
        };
    }
}
