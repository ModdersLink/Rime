using System.IO;
using System.Linq;
using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;
using Xunit;

namespace RimeLib.Tests.CodeGen;

/// <summary>
/// The shared interfaces over two synthetic games (PLAN_MULTIGAME.md, phases 3 and 5). GameA's Entity derives
/// Mid, which declares Moved; GameB's Entity derives DataContainer and declares Moved itself, holds Enabled as a
/// float where GameA has a bool, names the class Target holds where GameA doesn't, and has an enum member
/// GameA hasn't.
/// </summary>
public class SharedModelTest
{
    private static TypeSchema Class(string p_Name, string? p_Base, int p_Size, params FieldSchema[] p_Fields) => new()
    {
        Name = p_Name, Kind = TypeKind.Class, Module = "Test", Base = p_Base, Alignment = 4, Size = p_Size,
        Fields = p_Fields.Length == 0 ? null : [.. p_Fields], Source = SchemaSource.Ebx,
    };

    private static TypeSchema Struct(string p_Name, params FieldSchema[] p_Fields) => new()
    {
        Name = p_Name, Kind = TypeKind.Struct, Module = "Test", Alignment = 4, Size = 16, Fields = [.. p_Fields], Source = SchemaSource.Ebx,
    };

    private static TypeSchema Enum(string p_Name, params string[] p_Members) => new()
    {
        Name = p_Name, Kind = TypeKind.Enum, Module = "Test", Alignment = 4, Size = 4, Source = SchemaSource.Ebx,
        Members = p_Members.Select((p_M, i) => new EnumMemberSchema { Name = p_M, Value = i }).ToList(),
    };

    private static FieldSchema Field(string p_Name, string p_Type, uint p_Offset, bool p_Array = false) =>
        new() { Name = p_Name, Type = p_Type, Offset = p_Offset, Array = p_Array };

    private static GameSchema GameA() => new()
    {
        Game = "GameA", Engine = "Frostbite2013_2",
        Types =
        [
            Class("DataContainer", null, 8),
            Class("Mid", "DataContainer", 12, Field("Moved", Primitives.Int32, 8)),
            Class("Entity", "Mid", 64, Field("Enabled", Primitives.Boolean, 12), Field("Mode", "Mode", 16), Field("Modes", "Mode", 20, true),
                Field("Pos", "Vec", 32), Field("Target", "DataContainer", 48)),
            Class("Other", "DataContainer", 8),
            Struct("Vec", Field("x", Primitives.Float32, 0)),
            Enum("Mode", "Mode_A", "Mode_B"),
        ],
    };

    private static GameSchema GameB() => new()
    {
        Game = "GameB", Engine = "Frostbite2013_2",
        Types =
        [
            Class("DataContainer", null, 8),
            Class("Mid", "DataContainer", 8),
            Class("Entity", "DataContainer", 64, Field("Moved", Primitives.Int32, 8), Field("Enabled", Primitives.Float32, 12), Field("Mode", "Mode", 16),
                Field("Extra", Primitives.Int32, 20), Field("Target", "Other", 24), Field("Pos", "Vec", 32)),
            Class("Other", "DataContainer", 8),
            Struct("Vec", Field("x", Primitives.Float32, 0)),
            Enum("Mode", "Mode_A", "Mode_C"),
        ],
    };

    private static SharedModel Build(SchemaOverrides? p_Overrides = null) => SharedModel.Build([GameA(), GameB()], p_Overrides);

    private static SchemaOverrides Overrides(string p_Game, GameOverrides p_Overrides) =>
        new() { Games = { [p_Game] = p_Overrides } };

    [Fact]
    public void Interfaces_InheritOnlyTheBasesEveryGameAgreesOn()
    {
        var s_Model = Build();
        var s_Entity = s_Model.Interfaces["Entity"];

        // Only GameA's Entity is a Mid, so IEntity isn't: `is IMid` is true only for GameA's.
        Assert.Equal(["DataContainer"], s_Entity.Bases);
        Assert.Contains(s_Model.Conflicts.Values.SelectMany(p_L => p_L), p_L => p_L == "`Entity`: GameA Mid, GameB DataContainer; leaves out `Mid`");

        // Moved is IMid's, and IEntity's too, as both games' Entity have it (GameA's through Mid).
        Assert.Equal(["Moved"], s_Model.Interfaces["Mid"].Members.Select(p_M => p_M.Name));
        Assert.Equal(["Extra", "Mode", "Modes", "Moved", "Pos", "Target"], s_Entity.Members.Select(p_M => p_M.Name).Order());

        var s_Members = s_Entity.Members.ToDictionary(p_M => p_M.Name);
        Assert.Equal(["GameB"], s_Members["Extra"].Games);
        Assert.Equal(["GameA", "GameB"], s_Members["Moved"].Games.Order());
        Assert.Equal(new Shape(ShapeKind.Enum, "Mode", true), s_Members["Modes"].Shape);

        // GameA doesn't name Target's class, GameB does.
        Assert.Equal(new Shape(ShapeKind.Reference, "Other", false), s_Members["Target"].Shape);
    }

    [Fact]
    public void AFieldWhoseTypeDiffers_IsLeftOutAndReported()
    {
        var s_Model = Build();

        Assert.DoesNotContain(s_Model.Interfaces["Entity"].Members, p_M => p_M.Name == "Enabled");
        Assert.Contains(s_Model.Conflicts.Values.SelectMany(p_L => p_L), p_L => p_L.StartsWith("`Entity.Enabled`: GameA Boolean, GameB Float32"));
    }

    [Fact]
    public void SharedEnums_HoldEveryGamesMembers()
    {
        Assert.Equal(["Mode_A", "Mode_B", "Mode_C"], Build().Enums["Mode"].Members);
    }

    [Fact]
    public void Classes_ImplementWhatTheyHoldDifferentlyOrNotAtAll_Explicitly()
    {
        var s_Model = Build();
        string Describe(ExplicitMember p_E) => $"{p_E.Member}={p_E.Property ?? "missing"}";

        Assert.Equal(["Entity.Extra=missing", "Entity.Mode=Mode", "Entity.Modes=Modes"], s_Model.For("GameA").Explicit("Entity").Select(Describe).Order());
        Assert.Equal(["Entity.Mode=Mode", "Entity.Modes=missing"], s_Model.For("GameB").Explicit("Entity").Select(Describe).Order());

        // GameB's Mid lacks Moved; its Entity has it, implicitly.
        Assert.Equal(["Mid.Moved=missing"], s_Model.For("GameB").Explicit("Mid").Select(Describe));

        // The reference holds the member's class in both games.
        Assert.Equal("Other", s_Model.For("GameA").ReferenceTarget("Entity", "Target"));
    }

    [Fact]
    public void Overrides_RenameAFieldAndAliasAnEnumMember()
    {
        var s_Model = Build(Overrides("GameB", new GameOverrides
        {
            FieldRenames = { ["Entity.Enabled"] = "EnabledScale" },
            EnumAliases = { ["Mode.Mode_C"] = "Mode_B" },
        }));

        var s_Members = s_Model.Interfaces["Entity"].Members.ToDictionary(p_M => p_M.Name);
        Assert.Equal(new Shape(ShapeKind.Primitive, Primitives.Boolean, false), s_Members["Enabled"].Shape);
        Assert.Equal(new Shape(ShapeKind.Primitive, Primitives.Float32, false), s_Members["EnabledScale"].Shape);
        Assert.Contains(s_Model.For("GameB").Explicit("Entity"), p_E => p_E.Member.Name == "EnabledScale" && p_E.Property == "Enabled");
        Assert.Contains(s_Model.For("GameA").Explicit("Entity"), p_E => p_E.Member.Name == "EnabledScale" && p_E.Property == null);

        Assert.Equal(["Mode_A", "Mode_B"], s_Model.Enums["Mode"].Members);
    }

    [Theory]
    [InlineData("Mode.Mode_Z", "Mode_A", null, null)]
    [InlineData("Mode.Mode_C", "Mode_Nowhere", null, null)]
    [InlineData(null, null, "Entity.Nope", "Other")]
    [InlineData(null, null, "Entity.Enabled", "Extra")]
    public void AStaleOverride_FailsGeneration(string? p_Alias, string? p_AliasTarget, string? p_Rename, string? p_RenameTarget)
    {
        var s_Overrides = new GameOverrides();
        if (p_Alias != null)
            s_Overrides.EnumAliases[p_Alias] = p_AliasTarget!;
        if (p_Rename != null)
            s_Overrides.FieldRenames[p_Rename] = p_RenameTarget!;

        Assert.Throws<InvalidDataException>(() => Build(Overrides("GameB", s_Overrides)));
    }

    [Fact]
    public void AMemberReachedThroughBasesTheGamesDisagreeOn_IsDeclaredOnTheType()
    {
        // X's base moved from P to Q, and both have C: IX inherits neither, and declares C itself.
        GameSchema Game(string p_Game, string p_Base) => new()
        {
            Game = p_Game, Engine = "Frostbite2013_2",
            Types =
            [
                Class("DataContainer", null, 8),
                Class("P", "DataContainer", 12, Field("C", Primitives.Boolean, 8)),
                Class("Q", "DataContainer", 12, Field("C", Primitives.Boolean, 8)),
                Class("X", p_Base, 12),
            ],
        };

        var s_Model = SharedModel.Build([Game("GameA", "P"), Game("GameB", "Q")]);
        var s_Member = Assert.Single(s_Model.Interfaces["X"].Members);

        Assert.Equal(["DataContainer"], s_Model.Interfaces["X"].Bases);
        Assert.False(s_Member.Hides);
        Assert.Equal(("C", 2), (s_Member.Name, s_Member.Games.Count));
        Assert.Contains("\tbool C { get; set; }", SharedEmitter.EmitShared(s_Model).Single(p_F => p_F.Path == "Interfaces/IX.cs").Text);

        // Each game's class implements C with its base's property.
        Assert.Empty(s_Model.For("GameA").Explicit("X"));
        Assert.Empty(s_Model.For("GameB").Explicit("X"));
    }

    [Fact]
    public void AMemberInheritedFromTwoBases_IsRedeclared()
    {
        // The games order P and Q oppositely, and each declares C on a different one: X derives both in both
        // games, so IX : IP, IQ, and IP and IQ (whose games disagree) have their own C. X.C would be ambiguous.
        GameSchema Game(string p_Game, bool p_PFirst) => new()
        {
            Game = p_Game, Engine = "Frostbite2013_2",
            Types =
            [
                Class("DataContainer", null, 8),
                p_PFirst ? Class("P", "Q", 16, Field("C", Primitives.Boolean, 12)) : Class("P", "DataContainer", 12),
                p_PFirst ? Class("Q", "DataContainer", 12) : Class("Q", "P", 16, Field("C", Primitives.Boolean, 12)),
                Class("X", p_PFirst ? "P" : "Q", 16),
            ],
        };

        var s_Model = SharedModel.Build([Game("GameA", true), Game("GameB", false)]);
        var s_Member = Assert.Single(s_Model.Interfaces["X"].Members);

        Assert.Equal(["P", "Q"], s_Model.Interfaces["X"].Bases.Order());
        Assert.True(s_Member.Hides);
        Assert.Equal("C", s_Member.Name);
        Assert.Contains("\tnew bool C { get; set; }", SharedEmitter.EmitShared(s_Model).Single(p_F => p_F.Path == "Interfaces/IX.cs").Text);
    }

    [Fact]
    public void Emitters_WriteInterfacesClassesAndEnumMappings()
    {
        var s_Model = Build();
        var s_Shared = SharedEmitter.EmitShared(s_Model).ToDictionary(p_F => p_F.Path, p_F => p_F.Text);
        Assert.Contains("public interface IEntity : IDataContainer\n", s_Shared["Interfaces/IEntity.cs"]);
        Assert.Contains("\tIList<Mode> Modes { get; set; }\n", s_Shared["Interfaces/IEntity.cs"]);
        Assert.Contains("public interface IDataContainer : IDataContainerBase\n", s_Shared["Interfaces/IDataContainer.cs"]);
        Assert.Contains("public interface IVec : IEbxSerializable\n", s_Shared["Interfaces/IVec.cs"]);

        var s_Schema = GameA();
        var s_Emitter = TypeGenerator.CreateEmitter(s_Schema, null, s_Model.For("GameA"));
        var s_Entity = s_Emitter.Emit(s_Schema.Types.Single(p_T => p_T.Name == "Entity")).Text;

        Assert.Contains("using Types = RimeLib.Serialization.Types;\n", s_Entity);
        Assert.Contains("\t: fb.Test.Mid, Types.IEntity\n", s_Entity);
        Assert.Contains("public CtrRef<Types.IOther> Target { get; set; } = new();", s_Entity);
        Assert.Contains("public Types.IVec Pos { get; set; } = new fb.Test.Vec();", s_Entity);
        Assert.Contains("public Mode Mode { get; set; }", s_Entity);
        Assert.Contains("\tTypes.Mode Types.IEntity.Mode { get => RimeLib.Serialization.GameA.GameAEnums.ToShared(Mode); " +
                        "set => Mode = RimeLib.Serialization.GameA.GameAEnums.FromShared(value); }\n", s_Entity);
        Assert.Contains("\tint Types.IEntity.Extra { get => default; set => throw new Types.FieldNotInGameException(\"GameA\", \"Entity\", \"Extra\"); }\n", s_Entity);

        var s_Game = SharedEmitter.EmitGame(GameB(), s_Model.For("GameB"), TypeGenerator.CreateEmitter(GameB(), null, s_Model.For("GameB")))
            .ToDictionary(p_F => p_F.Path, p_F => p_F.Text);
        Assert.Contains("\t\tTypes.Mode.Mode_C => fb.Test.Mode.Mode_C,\n\t\t_ => throw new Types.EnumMemberNotInGameException(\"GameB\", p_Value),", s_Game["GameBEnums.cs"]);
        Assert.Contains("[typeof(Types.IEntity)] = () => new fb.Test.Entity(),", s_Game["GameBTypeFactory.cs"]);
        Assert.Contains("[assembly: Types.GameTypes(\"GameB\", RimeLib.Frostbite.EngineType.Frostbite2013_2, typeof(RimeLib.Serialization.GameB.GameBTypeFactory))]", s_Game["GameBTypeFactory.cs"]);
    }
}
