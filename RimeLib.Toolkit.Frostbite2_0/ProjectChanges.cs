using System.Collections;
using System.Reflection;
using System.Text.Json;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Frostbite2_0.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0;

/// <summary>
/// Makes the changes of a MapEditor project on the registered partitions, as the script of its mod does when the level loads: the
/// placed objects, the changes of the objects that the level has, and the changed values of assets.
/// </summary>
public class ProjectChanges(BuiltMod p_Mod, TextWriter p_Writer)
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    private const BindingFlags c_Field = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

    /// <summary>What a script calls the first axis of a <see cref="LinearTransform"/>.</summary>
    private const string c_FirstAxis = "left";

    private int m_LeftOut;

    /// <summary>The copies of a container and of what its changed fields lead to, by their own ids and those of the originals.</summary>
    private sealed record Copies(GUID Root, Dictionary<GUID, DataContainerBase> ById);

    /// <returns>A sentence for each kind of change that the scene does not have.</returns>
    public List<string> Apply(DatabasePartitionBase p_Level)
    {
        // The copies of assets come first, because other changes name them
        foreach (var s_Record in BuiltMod.Items(p_Mod.Data, "edits").OrderBy(p_Record => Kind(p_Record) != "duplicate"))
            Try(s_Record, () => ChangeAsset(s_Record));

        PlaceObjects(p_Level);
        ChangeLevelObjects();

        List<string> s_Notes = [];
        if (m_LeftOut > 0)
            s_Notes.Add($"{m_LeftOut} changes of the project are not in the scene.");

        var s_Colours = BuiltMod.Items(p_Mod.Data, "shaders").Count() + BuiltMod.Items(p_Mod.Data, "objects").Concat(BuiltMod.Items(p_Mod.Data, "vanilla"))
            .Count(p_Object => p_Object.TryGetProperty("materials", out var s_HasColours) && s_HasColours.ValueKind == JsonValueKind.True);
        if (s_Colours > 0)
            s_Notes.Add($"{s_Colours} surfaces with changed materials keep their old color in the scene.");
        return s_Notes;
    }

    /// <summary>The parts of the project's world join the level, and their objects get their looks and values.</summary>
    private void PlaceObjects(DatabasePartitionBase p_Level)
    {
        if (!p_Mod.Data.TryGetProperty("world", out var s_World))
            return;

        var s_Partition = Id(s_World.GetProperty("partition"));

        // A map of the project has them already
        if (!p_Mod.Data.TryGetProperty("level", out _))
        {
            foreach (var s_Part in BuiltMod.Items(s_World, "parts"))
            {
                var s_Reference = s_Types.CreateEmpty<IWorldPartReferenceObjectData>(p_New => { ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(Id(s_Part)); ((DataContainerBase)p_New).Partition = p_Level; });
                s_Reference.Blueprint.SetValue(new CtrRefBase(s_Partition, new DataContainerId.Guid(Id(s_Part))));
                Join(p_Level, (DataContainerBase)s_Reference);
                ((ILevelData)p_Level.PrimaryInstance).Objects.Add(new SharedRef<IGameObjectData>(p_Level.PartitionGuid, ((DataContainerBase)s_Reference).InstanceId));
            }
        }

        var s_Ids = s_World.GetProperty("objects");
        foreach (var s_Object in BuiltMod.Items(p_Mod.Data, "objects"))
        {
            Try(s_Object, () =>
            {
                var s_Reference = (IReferenceObjectData)Find(Reference(s_Partition, s_Ids.GetProperty(s_Object.GetProperty("id").GetString()!)));
                SetVariation(s_Reference, s_Object);
                ChangeCopy(s_Reference, s_Object);
            });
        }
    }

    private void ChangeLevelObjects()
    {
        // Copies of groups start as the groups that the level has, so they come first. The values come last, because they need a
        // copy of a group with the members that it has then.
        var s_Changes = BuiltMod.Items(p_Mod.Data, "vanilla").ToArray();
        foreach (var s_Change in s_Changes.Where(IsCopyOfGroup))
        {
            foreach (var s_Record in BuiltMod.Items(s_Change, "new"))
                Try(s_Record, () => ChangeAsset(s_Record));
            Try(s_Change, () => ChangeCopy(FindReference(s_Change), s_Change));
        }

        var s_WithValues = new List<System.Action>();
        foreach (var s_Change in s_Changes)
        {
            Try(s_Change, () =>
            {
                var s_Reference = FindReference(s_Change);
                s_Reference.Excluded = s_Change.GetProperty("excluded").GetBoolean();
                if (s_Change.TryGetProperty("transform", out var s_Place))
                    s_Reference.BlueprintTransform = Transform([.. s_Place.EnumerateArray().Select(p_Number => p_Number.GetSingle())]);
                if (!IsCopyOfGroup(s_Change))
                    s_WithValues.Add(() => Try(s_Change, () => ChangeCopy(s_Reference, s_Change)));
                SetVariation(s_Reference, s_Change);
            });
        }

        foreach (var s_ChangeValues in s_WithValues)
            s_ChangeValues();
    }

    private static bool IsCopyOfGroup(JsonElement p_Change) => p_Change.TryGetProperty("new", out _);

    private static IReferenceObjectData FindReference(JsonElement p_Change) => (IReferenceObjectData)Find(Reference(p_Change));

    private static LinearTransform Transform(float[] p_Numbers)
    {
        Vec3 Axis(int p_First) => new() { x = p_Numbers[p_First], y = p_Numbers[p_First + 1], z = p_Numbers[p_First + 2] };
        return new LinearTransform { right = Axis(0), up = Axis(3), forward = Axis(6), trans = Axis(9) };
    }

    private static void SetVariation(IReferenceObjectData p_Reference, JsonElement p_Change)
    {
        if (!p_Change.TryGetProperty("variation", out var s_Name) || s_Name.GetUInt32() == 0)
            return;

        var s_Variation = PartitionRegistry.Partitions.Select(p_Partition => p_Partition.PrimaryInstance).OfType<IObjectVariation>().FirstOrDefault(p_Variation => p_Variation.NameHash == s_Name.GetUInt32())
                          ?? throw new InvalidDataException($"There is no variation {s_Name}.");
        p_Reference.ObjectVariation.SetValue(new CtrRefBase(((DataContainerBase)s_Variation).Partition!.PartitionGuid, ((DataContainerBase)s_Variation).InstanceId));
    }

    /// <summary>Gives a placed object a blueprint of its own with the changed values.</summary>
    private void ChangeCopy(IReferenceObjectData p_Reference, JsonElement p_Object)
    {
        if (!BuiltMod.Items(p_Object, "edits").Any())
            return;

        var (s_Blueprint, s_Copies) = CopyWithEdits((CtrRefBase)p_Reference.Blueprint, p_Object);
        foreach (var s_Nested in BuiltMod.Items(p_Object, "variations"))
            Try(s_Nested, () => SetVariation((IReferenceObjectData)Follow(s_Blueprint, Steps(s_Nested), s_Copies), s_Nested));
    }

    /// <summary>Lets a reference point at a copy of its container that has the id and the edits of a change.</summary>
    private (DataContainerBase Root, Copies Copies) CopyWithEdits(CtrRefBase p_Reference, JsonElement p_Change)
    {
        var s_Copies = new Copies(Id(p_Change.GetProperty("guid")), []);
        var s_Root = Copy(p_Reference, s_Copies);

        var s_Edits = BuiltMod.Items(p_Change, "edits").Where(p_Edit => Try(p_Edit, () =>
        {
            var s_Steps = Steps(p_Edit);
            Follow(s_Root, Kind(p_Edit) == "copy" ? s_Steps : s_Steps[..^1], s_Copies);
        })).ToArray();

        foreach (var s_Copy in s_Copies.ById.Values)
            Reconnect(s_Copy, s_Copies);

        foreach (var s_Edit in s_Edits.Where(p_Edit => Kind(p_Edit) != "copy"))
            Try(s_Edit, () => Change(s_Root, s_Edit, s_Copies));

        return (s_Root, s_Copies);
    }

    private static string? Kind(JsonElement p_Record) => p_Record.GetProperty("op").GetString();

    private bool Try(JsonElement p_Change, System.Action p_Action)
    {
        try
        {
            p_Action();
            return true;
        }
        catch (Exception s_Error) when (s_Error is InvalidDataException or InvalidCastException or InvalidOperationException or KeyNotFoundException or FormatException
                                         or ArgumentException or JsonException)
        {
            ++m_LeftOut;
            p_Writer.WriteLine($"Change left out: {Label(p_Change)}: {s_Error.Message}");
            return false;
        }
    }

    private static JsonElement Label(JsonElement p_Change)
    {
        foreach (var s_Name in (string[])["label", "id", "instance"])
        {
            if (p_Change.TryGetProperty(s_Name, out var s_Label))
                return s_Label;
        }

        return p_Change;
    }

    /// <summary>A change for all that use an asset, or a copy of it.</summary>
    private void ChangeAsset(JsonElement p_Record)
    {
        var s_Target = p_Record.GetProperty("target");
        // Assets that the level does not load, for example of weapons, give no light
        if (!PartitionRegistry.TryGetPartition(Id(s_Target.GetProperty("partition")), out var s_Partition))
            return;

        if (Kind(p_Record) != "duplicate")
            Change(Find(Reference(s_Target)), p_Record, null);
        else if (p_Record.TryGetProperty("type", out _))
            Create(p_Record, s_Partition);
        else
            CopyWithEdits(Reference(s_Target), p_Record);
    }

    private void Change(DataContainerBase p_Root, JsonElement p_Record, Copies? p_Copies)
    {
        var s_Steps = Steps(p_Record);
        var s_Holder = Follow(p_Root, s_Steps[..^1], p_Copies);
        if (Kind(p_Record) == "set")
        {
            Set(s_Holder, s_Steps[^1], p_Record.GetProperty("value"), p_Copies);
            return;
        }

        var s_List = (IList)Get(s_Holder, s_Steps[^1], p_Copies)!;
        if (Kind(p_Record) == "add")
        {
            var s_New = NewElement(s_List, p_Record.GetProperty("element"), p_Root.Partition!, p_Copies);
            s_List.Insert(p_Record.TryGetProperty("index", out var s_Index) ? System.Math.Min(s_Index.GetInt32() - 1, s_List.Count) : s_List.Count, s_New);
        }
        else if (s_List is IRefArray)
        {
            s_List.RemoveAt(IndexOf(s_List, Id(p_Record.GetProperty("key")), p_Copies));
        }
    }

    private object NewElement(IList p_List, JsonElement p_Element, DatabasePartitionBase p_Partition, Copies? p_Copies)
    {
        var s_New = p_Element.TryGetProperty("source", out var s_Source) ? CopyWithEdits(Reference(s_Source), p_Element).Root : Create(p_Element, p_Partition);

        if (p_Element.TryGetProperty("fields", out var s_Fields))
        {
            foreach (var s_Field in s_Fields.EnumerateObject())
            {
                JsonElement[] s_Steps = [.. s_Field.Name.Split('.').Select(p_Step => JsonSerializer.SerializeToElement(p_Step))];
                Set(Follow(s_New, s_Steps[..^1], p_Copies), s_Steps[^1], s_Field.Value.GetProperty("value"), p_Copies);
            }
        }

        if (s_New is not DataContainerBase s_Container)
            return s_New;

        p_Copies?.ById.Add(IdOf(s_Container.InstanceId), s_Container);

        var s_Reference = (CtrRefBase)Activator.CreateInstance(ElementType(p_List.GetType()))!;
        s_Reference.SetValue(s_Container.Partition!.PartitionGuid, s_Container.InstanceId);
        return s_Reference;
    }

    /// <summary>A new structure, or a new container in a partition.</summary>
    private static object Create(JsonElement p_Element, DatabasePartitionBase p_Partition)
    {
        var s_Type = s_Types.FindType(p_Element.GetProperty("type").GetString()!) ?? throw new InvalidDataException($"There is no type {p_Element.GetProperty("type")}.");
        var s_New = GameTypes.CreateEmpty(s_Type);
        if (s_New is DataContainerBase s_Container)
        {
            s_Container.InstanceId = new DataContainerId.Guid(Id(p_Element.GetProperty("guid")));
            Join(p_Partition, s_Container);
        }

        return s_New;
    }

    private static JsonElement[] Steps(JsonElement p_Record) => [.. BuiltMod.Items(p_Record, "path")];

    /// <summary>What a path leads to. With copies, all containers on the way become copies.</summary>
    private static object Follow(object p_Root, JsonElement[] p_Steps, Copies? p_Copies)
    {
        var s_Holder = p_Root;
        foreach (var s_Step in p_Steps)
        {
            s_Holder = Get(s_Holder, s_Step, p_Copies) switch
            {
                CtrRefBase s_Reference when p_Copies is not null => Copy(s_Reference, p_Copies),
                CtrRefBase s_Reference => Find(s_Reference),
                { } s_Value => s_Value,
                null => throw new InvalidDataException($"{s_Step} is empty."),
            };
        }

        return s_Holder;
    }

    private static object? Get(object p_Holder, JsonElement p_Step, Copies? p_Copies) =>
        p_Holder is IList s_List ? s_List[Index(s_List, p_Step, p_Copies)] : Property(p_Holder, p_Step).GetValue(p_Holder);

    private static void Set(object p_Holder, JsonElement p_Step, JsonElement p_Value, Copies? p_Copies)
    {
        if (p_Holder is IList s_List)
        {
            s_List[Index(s_List, p_Step, p_Copies)] = Value(ElementType(s_List.GetType()), p_Value, p_Copies);
            return;
        }

        var s_Property = Property(p_Holder, p_Step);
        s_Property.SetValue(p_Holder, s_Property.PropertyType.IsAssignableTo(typeof(IList)) ? List(s_Property.PropertyType, p_Value, p_Copies) : Value(s_Property.PropertyType, p_Value, p_Copies));
    }

    /// <summary>The names in a path start with a small letter.</summary>
    private static PropertyInfo Property(object p_Holder, JsonElement p_Name) => Property(p_Holder.GetType(), p_Name.GetString()!);

    private static PropertyInfo Property(Type p_Type, string p_Name) =>
        p_Type.GetProperty(p_Type.IsAssignableTo(typeof(ILinearTransform)) && p_Name == c_FirstAxis ? nameof(LinearTransform.right) : p_Name, c_Field) ?? throw new InvalidDataException($"{p_Type.Name} has no field {p_Name}.");

    /// <param name="p_Step">A number from 1, or the id of the element.</param>
    private static int Index(IList p_List, JsonElement p_Step, Copies? p_Copies)
    {
        if (p_Step.ValueKind == JsonValueKind.Object)
            return IndexOf(p_List, Id(p_Step.GetProperty("guid")), p_Copies);

        var s_Index = p_Step.GetInt32() - 1;
        return s_Index >= 0 && s_Index < p_List.Count ? s_Index : throw new InvalidDataException($"The list has no element {p_Step}.");
    }

    private static int IndexOf(IList p_List, GUID p_Id, Copies? p_Copies)
    {
        var s_Copy = p_Copies?.ById.GetValueOrDefault(p_Id)?.InstanceId;
        for (var i = 0; i < p_List.Count; ++i)
        {
            if (p_List[i] is CtrRefBase { InstanceId: DataContainerId.Guid s_Id } && (s_Id.Id == p_Id || s_Id.Equals(s_Copy)))
                return i;
        }

        throw new InvalidDataException($"The list has no element {p_Id}.");
    }

    private static object? Value(Type p_Type, JsonElement p_Value, Copies? p_Copies)
    {
        if (p_Type.IsAssignableTo(typeof(CtrRefBase)))
        {
            var s_Reference = (CtrRefBase)Activator.CreateInstance(p_Type)!;
            var s_Id = Id(p_Value.GetProperty("instance"));
            if (p_Copies?.ById.GetValueOrDefault(s_Id) is { } s_Copy)
                s_Reference.SetValue(s_Copy.Partition!.PartitionGuid, s_Copy.InstanceId);
            else if (s_Id != GUID.Empty)
                s_Reference.SetValue(Id(p_Value.GetProperty("partition")), new DataContainerId.Guid(s_Id));
            return s_Reference;
        }

        if (p_Type.IsAssignableTo(typeof(EbxSerializable)))
        {
            var s_Structure = GameTypes.CreateEmpty(p_Type);
            foreach (var s_Field in p_Value.EnumerateObject())
                Set(s_Structure, JsonSerializer.SerializeToElement(s_Field.Name), s_Field.Value, p_Copies);
            return s_Structure;
        }

        if (p_Type == typeof(GUID))
            return Id(p_Value);

        return p_Type.IsEnum ? Enum.ToObject(p_Type, p_Value.GetInt64()) : p_Value.Deserialize(p_Type);
    }

    /// <summary>The elements of a RefArray are references to its type.</summary>
    private static Type ElementType(Type p_List)
    {
        var s_Type = p_List.GetGenericArguments()[0];
        return p_List.IsAssignableTo(typeof(IRefArray)) ? typeof(CtrRef<>).MakeGenericType(s_Type) : s_Type;
    }

    private static IList List(Type p_Type, JsonElement p_Values, Copies? p_Copies)
    {
        var s_List = (IList)Activator.CreateInstance(p_Type)!;
        if (p_Values.ValueKind == JsonValueKind.Array)
        {
            foreach (var s_Value in p_Values.EnumerateArray())
                s_List.Add(Value(ElementType(p_Type), s_Value, p_Copies));
        }

        return s_List;
    }

    /// <summary>Lets a reference point at the copy of its container, and makes the copy if there is none.</summary>
    private static DataContainerBase Copy(CtrRefBase p_Reference, Copies p_Copies)
    {
        var s_Id = IdOf(p_Reference.InstanceId);
        if (!p_Copies.ById.TryGetValue(s_Id, out var s_Copy))
        {
            var s_Original = Find(p_Reference);
            var s_NewId = p_Copies.ById.Count == 0 ? p_Copies.Root : LevelWorld.Derive($"{p_Copies.Root}/{s_Id}".ToUpperInvariant());
            s_Copy = (DataContainerBase)Activator.CreateInstance(s_Original.GetType())!;
            foreach (var s_Field in ValueCloner.Fields(s_Original.GetType()))
                s_Field.SetValue(s_Copy, ValueCloner.Clone(s_Field.GetValue(s_Original)));

            s_Copy.InstanceId = new DataContainerId.Guid(s_NewId);
            Join(Partition(p_Reference.PartitionGuid), s_Copy);
            p_Copies.ById.Add(s_Id, s_Copy);
            p_Copies.ById.Add(s_NewId, s_Copy);
        }

        p_Reference.SetValue(s_Copy.Partition!.PartitionGuid, s_Copy.InstanceId);
        return s_Copy;
    }

    /// <summary>The connections of a copy lead to the other copies.</summary>
    private static void Reconnect(DataContainerBase p_Container, Copies p_Copies)
    {
        if (p_Container is not IDataBusData s_Bus)
            return;

        var s_Ends = s_Bus.PropertyConnections.SelectMany(p_Connection => new CtrRefBase[] { (CtrRefBase)p_Connection.Source, (CtrRefBase)p_Connection.Target })
            .Concat(s_Bus.LinkConnections.SelectMany(p_Connection => new CtrRefBase[] { (CtrRefBase)p_Connection.Source, (CtrRefBase)p_Connection.Target }))
            .Concat((s_Bus as IEntityBusData)?.EventConnections.SelectMany(p_Connection => new CtrRefBase[] { (CtrRefBase)p_Connection.Source, (CtrRefBase)p_Connection.Target }) ?? []);
        foreach (var s_End in s_Ends)
        {
            if (s_End.InstanceId is DataContainerId.Guid s_Id && p_Copies.ById.TryGetValue(s_Id.Id, out var s_Copy))
                s_End.SetValue(s_Copy.Partition!.PartitionGuid, s_Copy.InstanceId);
        }
    }

    private static void Join(DatabasePartitionBase p_Partition, DataContainerBase p_New)
    {
        if (!p_Partition.AddInstance(p_New))
            throw new InvalidDataException($"{p_Partition.Name} already has {p_New.InstanceId}.");

        p_New.Partition = p_Partition;
    }

    private static DataContainerBase Find(CtrRefBase p_Reference) =>
        Partition(p_Reference.PartitionGuid).FindInstance(p_Reference.InstanceId) ?? throw new InvalidDataException($"The level has no object {p_Reference.InstanceId}.");

    private static DatabasePartitionBase Partition(GUID p_Id) =>
        PartitionRegistry.TryGetPartition(p_Id, out var s_Partition) ? s_Partition : throw new InvalidDataException($"The level has no partition {p_Id}.");

    private static CtrRefBase Reference(JsonElement p_Target) => Reference(Id(p_Target.GetProperty("partition")), p_Target.GetProperty("instance"));

    private static CtrRefBase Reference(GUID p_Partition, JsonElement p_Id) => new(p_Partition, new DataContainerId.Guid(Id(p_Id)));

    private static GUID IdOf(DataContainerId p_Id) => ((DataContainerId.Guid)p_Id).Id;

    private static GUID Id(JsonElement p_Text) => new(p_Text.GetString()!);
}
