using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Extraction;
using RimeLib.CodeGen.Schema;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using Xunit;

// Types for the extractor to read: an fb.* namespace in this assembly, with names nothing else uses.
namespace fb.RimeCodeGenTest
{
    [ContainerType(1, 4)]
    public enum CgMode : int
    {
        CgMode_Off = 0,
        CgMode_On = 1,
    }

    [ContainerType(4, 8)]
    public class CgPair : EbxSerializable
    {
        [ContainerField(0x0)]
        public float a { get; set; }

        [ContainerField(0x4)]
        public float b { get; set; }
    }

    [ContainerType(8, 16)]
    public class CgRoot : DataContainerBase
    {
    }

    [ContainerType(8, 40)]
    public class CgBase : CgRoot
    {
        [ContainerField(0x10), LayoutImmutable, Blittable]
        public int Priority { get; set; } = 3;

        [ContainerField(0x14)]
        public CgMode CgMode { get; set; } = CgMode.CgMode_Off;
    }

    [ContainerType(8, 64)]
    public class CgDerived : CgBase
    {
        public CgDerived()
        {
            Priority = 7;
        }

        [ContainerField(0x18), Homogeneous]
        public CgPair Pair { get; set; } = new() { b = 2.5f, a = 1.0f };

        [ContainerField(0x20)]
        public CgPair Bare { get; set; } = new();

        [ContainerField(0x28)]
        public string Label { get; set; } = "x";

        [ContainerField(0x30)]
        public CtrRef<CgBase> Next { get; set; } = new();

        [ContainerField(0x38)]
        public List<float> Weights { get; set; } = new();

        [ContainerField(0x3c)]
        public float NoDefault { get; set; }
    }
}

namespace RimeLib.Tests.CodeGen
{
    public class TypeGenerationTest
    {
        private static GameSchema Extract() =>
            ReflectionSchemaExtractor.Extract(typeof(TypeGenerationTest).Assembly, "TestGame", "Frostbite2013_2", p_RecordDefaults: true);

        [Fact]
        public void Extractor_ReadsLayoutDefaultsAndOverrides()
        {
            var s_Types = Extract().Types.ToDictionary(p_T => p_T.Name);
            var s_Derived = s_Types["CgDerived"];

            Assert.Equal(TypeKind.Class, s_Derived.Kind);
            Assert.Equal("RimeCodeGenTest", s_Derived.Module);
            Assert.Equal("CgBase", s_Derived.Base);
            Assert.Equal(TypeKind.Struct, s_Types["CgPair"].Kind);
            Assert.Equal(TypeKind.Enum, s_Types["CgMode"].Kind);

            var s_Fields = s_Derived.Fields!.ToDictionary(p_F => p_F.Name);

            // Initializer order is kept; a bare new() and a field with no initializer have no default.
            Assert.Equal(["b", "a"], ((JsonObject)s_Fields["Pair"].Default!).Select(p_P => p_P.Key));
            Assert.Null(s_Fields["Bare"].Default);
            Assert.Null(s_Fields["NoDefault"].Default);
            Assert.Equal("x", s_Fields["Label"].Default!.GetValue<string>());

            Assert.Equal("CgBase", s_Fields["Next"].Type);
            Assert.False(s_Fields["Next"].Array);
            Assert.Equal(Primitives.Float32, s_Fields["Weights"].Type);
            Assert.True(s_Fields["Weights"].Array);

            Assert.Equal(7, s_Derived.Overrides!["Priority"]!.GetValue<int>());
            Assert.Equal("CgMode_Off", s_Types["CgBase"].Fields![1].Default!.GetValue<string>());
        }

        [Fact]
        public void Fb2013_2_EmitsDefaultsOverridesAndPaddedSerialize()
        {
            var s_Schema = Extract();
            var s_Text = TypeGenerator.EmitAll(s_Schema).Single(p_F => p_F.Path == "CgDerived.cs").Text;

            // The float array would count as Core, but the game has no Core type, so no fb.Core namespace to import;
            // the type's own module is never imported.
            Assert.Contains("using RimeLib.Serialization;\n\n\nnamespace", s_Text);
            Assert.DoesNotContain("using fb.Core;", s_Text);
            Assert.Contains("namespace fb.RimeCodeGenTest;\n\n[ContainerType(8, 64)]\npublic class CgDerived\n\t: fb.RimeCodeGenTest.CgBase\n{\n", s_Text);
            Assert.Contains("\tpublic CgDerived()\n\t{\n\t\t//CgBase\n\t\tPriority = 7;\n\t}\n\t\n", s_Text);
            Assert.Contains("\tpublic CgPair Pair { get; set; } = new()\n\t{\n\t\tb = 2.500f,\n\t\ta = 1.000f,\n\t};\n", s_Text);
            Assert.Contains("\tpublic CgPair Bare { get; set; } = new();\n", s_Text);
            Assert.Contains("\tpublic string Label { get; set; } = @\"x\";\n", s_Text);
            Assert.Contains("\tpublic CtrRef<CgBase> Next { get; set; } = new();\n", s_Text);
            Assert.Contains("\tpublic float NoDefault { get; set; }\n", s_Text);
            Assert.Contains("[ContainerField(0x18), Homogeneous, JsonProperty(Order = 24)]", s_Text);

            // Base size 40, so Pair (at 24, inside the base's size) needs no padding; Next is 4 bytes in an 8-byte slot.
            Assert.Contains(
                "\t\tbase.Serialize(p_Writer, p_EbxWriter);\n" +
                "\t\tPair.Serialize(p_Writer, p_EbxWriter);\n" +
                "\t\tBare.Serialize(p_Writer, p_EbxWriter);\n" +
                "\t\tp_Writer.Write(p_EbxWriter.WriteString(Label));\n" +
                "\t\tp_Writer.Write(p_EbxWriter.WriteImport(Next));\n" +
                "\t\tp_Writer.WriteNullBytes(4);\n" +
                "\t\t(RimeWriter Writer, uint ArrayIndex) s_Weights = p_EbxWriter.GetArrayWriter(Weights.GetType(), Weights.Count);\n" +
                "\t\tp_Writer.Write(s_Weights.ArrayIndex);\n" +
                "\t\tforeach (var s_Entry in Weights)\n" +
                "\t\t{\n" +
                "\t\t\ts_Weights.Writer.Write(s_Entry);\n" +
                "\t\t}\n" +
                "\t\tp_Writer.Write(NoDefault);\n" +
                "\t}\n}\n\n", s_Text);
        }

        [Fact]
        public void Fb2013_2_QualifiesAnEnumDefaultOnlyWhereThePropertyHasItsName()
        {
            var s_Text = TypeGenerator.EmitAll(Extract()).Single(p_F => p_F.Path == "CgBase.cs").Text;

            Assert.Contains("public CgMode CgMode { get; set; } = fb.RimeCodeGenTest.CgMode.CgMode_Off;", s_Text);
        }

        [Fact]
        public void Fb2_0_EmitsBlockNamespaceAndNoDefaults()
        {
            var s_Schema = Extract();
            s_Schema.Engine = "Frostbite2_0";
            var s_Files = TypeGenerator.EmitAll(s_Schema).ToDictionary(p_F => p_F.Path, p_F => p_F.Text);

            Assert.Contains("namespace fb\n{\n\t[ContainerType(8, 64)]\n\tpublic class CgDerived :\n\t\tCgBase\n\t{\n", s_Files["CgDerived.cs"]);
            Assert.Contains("\t\t[ContainerField(16), LayoutImmutable, Blittable, JsonProperty(Order = 16)]\n\t\tpublic int Priority { get; set; }\n\n", s_Files["CgBase.cs"]);
            Assert.Contains("\t\tpublic CgMode CgMode { get; set; } = new();\n", s_Files["CgBase.cs"]);
            Assert.Contains("\t\tpublic float a { get; set; }\n\t\t\n", s_Files["CgPair.cs"]);
            Assert.Contains("\t\t\tp_Writer.Write(b);\n\t\t}\n\t}\n}\n", s_Files["CgPair.cs"]);
            Assert.Contains("\t\tCgMode_Off = 0,\n\t\tCgMode_On = 1\n\t}\n\n}\n", s_Files["CgMode.cs"]);
        }

        [Fact]
        public void NestedTypeNames_MapToClassAndFileNames()
        {
            var s_Schema = new GameSchema
            {
                Game = "TestGame",
                Engine = "Frostbite2013_2",
                Types =
                [
                    new TypeSchema { Name = "Outer", Kind = TypeKind.Class, Module = "Core", Alignment = 8, Size = 16 },
                    new TypeSchema { Name = "Outer::Inner", Kind = TypeKind.Class, Module = "Core", Base = "Outer", Alignment = 8, Size = 16 },
                ],
            };

            var (s_Path, s_Text) = TypeGenerator.EmitAll(s_Schema).Single(p_F => p_F.Path.Contains("Inner"));

            Assert.Equal("Outer__Inner.cs", s_Path);
            Assert.Contains("public class Outer_Inner\n\t: fb.Core.Outer\n", s_Text);
        }

        [Fact]
        public void AFieldNamedLikeABaseField_IsRenamedAndKeepsItsName()
        {
            var s_Schema = new GameSchema
            {
                Game = "TestGame",
                Engine = "Frostbite2_0",
                Types =
                [
                    new TypeSchema { Name = "Base", Kind = TypeKind.Struct, Alignment = 4, Size = 4, Fields = [new FieldSchema { Name = "Flag", Type = Primitives.Boolean }] },
                    new TypeSchema { Name = "Derived", Kind = TypeKind.Struct, Base = "Base", Alignment = 4, Size = 8, Fields = [new FieldSchema { Name = "Flag", Type = Primitives.Boolean, Offset = 4 }] },
                ],
            };

            var s_Text = TypeGenerator.EmitAll(s_Schema).Single(p_F => p_F.Path == "Derived.cs").Text;

            Assert.Contains("[ContainerField(4, Name = \"Flag\"), JsonProperty(Order = 4)]\n\t\tpublic bool Flag_ { get; set; }", s_Text);
            Assert.Contains("p_Writer.Write(Flag_);\n\t\t\tp_Writer.WriteNullBytes(3);", s_Text);
        }

        [Fact]
        public void SchemaStore_RoundTrips()
        {
            var s_Schema = Extract();
            var s_Json = SchemaStore.Serialize(s_Schema);

            Assert.Equal(s_Json, SchemaStore.Serialize(SchemaStore.Deserialize(s_Json)));
            Assert.Equal(
                TypeGenerator.EmitAll(s_Schema).Select(p_F => p_F.Text),
                TypeGenerator.EmitAll(SchemaStore.Deserialize(s_Json)).Select(p_F => p_F.Text));
        }

        [Fact]
        public void HandWrittenMembers_GoAtTheEndOfTheClass()
        {
            var s_Members = new Dictionary<string, string> { ["CgPair"] = "\n\t\tpublic override string ToString() => $\"{a} {b}\";\n" };
            var s_Schema = Extract();
            s_Schema.Engine = "Frostbite2_0";

            var s_Text = TypeGenerator.EmitAll(s_Schema, s_Members).Single(p_F => p_F.Path == "CgPair.cs").Text;

            Assert.EndsWith("\t\t}\n\n\t\tpublic override string ToString() => $\"{a} {b}\";\n\t}\n}\n", s_Text);
        }
    }
}
