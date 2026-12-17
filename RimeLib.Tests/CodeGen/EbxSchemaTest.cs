using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Schema;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2013_2.Ebx;
using Xunit;

namespace RimeLib.Tests.CodeGen
{
    public class EbxSchemaTest
    {
        private static MemberInfoFlags Flags(FieldType p_Type, bool p_LayoutImmutable = false, bool p_Homogeneous = false) =>
            new() { Type = p_Type, LayoutImmutable = p_LayoutImmutable, Homogeneous = p_Homogeneous };

        private static FieldDescriptor Field(string p_Name, FieldType p_Type, ushort p_TypeIndex, int p_Offset, bool p_LayoutImmutable = false) =>
            new() { Name = p_Name, Flags = Flags(p_Type, p_LayoutImmutable), FieldType = p_TypeIndex, Offset = p_Offset };

        private static TypeDescriptor Type(string p_Name, FieldType p_Kind, uint p_FirstField, byte p_FieldCount, byte p_Alignment, ushort p_Size) =>
            new() { Name = p_Name, Flags = Flags(p_Kind), LayoutDescriptor = p_FirstField, FieldCount = p_FieldCount, Alignment = p_Alignment, Size = p_Size };

        /// <summary>
        /// A partition with no instances, only descriptors: DataContainer (0), CgData (1) deriving it, the enum
        /// CgMode (2), the struct CgVec (3), a float array type (4) and an enum array type (5) whose element,
        /// as in the games, names no enum (type index 0).
        /// </summary>
        private static byte[] Partition()
        {
            var s_Fields = new List<FieldDescriptor>
            {
                // CgData: 0..7
                Field("$", FieldType.Void, 0, 0),
                Field("Speed", FieldType.Float32, 0, 8, p_LayoutImmutable: true),
                Field("Mode", FieldType.Enum, 2, 12),
                Field("Pos", FieldType.ValueType, 3, 16),
                Field("Next", FieldType.Class, 1, 32),
                Field("Weights", FieldType.Array, 4, 36),
                Field("Any", FieldType.Class, 0, 40),
                Field("Modes", FieldType.Array, 5, 44),
                // CgMode: 8..9, values in the offsets
                Field("CgMode_Off", FieldType.Void, 0, 0),
                Field("CgMode_On", FieldType.Void, 0, 1),
                // CgVec: 10..11
                Field("x", FieldType.Float32, 0, 0),
                Field("y", FieldType.Float32, 0, 4),
                // array elements: 12, 13
                Field("member", FieldType.Float32, 0, 0),
                Field("member", FieldType.Enum, 0, 0),
            };
            var s_Types = new List<TypeDescriptor>
            {
                Type("DataContainer", FieldType.Class, 0, 0, 4, 8),
                Type("CgData", FieldType.Class, 0, 8, 4, 48),
                Type("CgMode", FieldType.Enum, 8, 2, 4, 4),
                Type("CgVec", FieldType.ValueType, 10, 2, 16, 16),
                Type("array", FieldType.Array, 12, 1, 4, 4),
                Type("array", FieldType.Array, 13, 1, 4, 4),
            };

            return Partition(s_Fields, s_Types);
        }

        private static byte[] Partition(List<FieldDescriptor> p_Fields, List<TypeDescriptor> p_Types)
        {
            var s_Strings = Encoding.UTF8.GetBytes(string.Join('\0', p_Fields.Select(p_F => p_F.Name).Concat(p_Types.Select(p_T => p_T.Name)).Distinct()) + "\0");

            using var s_Stream = new MemoryStream();
            using var s_Writer = new RimeWriter(s_Stream, p_ShouldDispose: false);
            new StreamingPartitionHeader
            {
                Magic = 0x0FB2D1CE,
                FieldDescriptorCount = (ushort)p_Fields.Count,
                TypeDescriptorCount = (ushort)p_Types.Count,
                TypeStringTableSize = (ushort)s_Strings.Length,
            }.Serialize(s_Writer);
            s_Writer.Align(16);
            s_Writer.Write(s_Strings);
            p_Fields.ForEach(p_F => p_F.Serialize(s_Writer));
            p_Types.ForEach(p_T => p_T.Serialize(s_Writer));
            s_Writer.Flush();
            return s_Stream.ToArray();
        }

        [Fact]
        public void SchemaReader_ReadsTypesFromDescriptorsOnly()
        {
            var s_Types = new EbxSchemaReader().ReadTypes(Partition())!.DistinctBy(p_T => p_T.Name).ToDictionary(p_T => p_T.Name);

            var s_Data = s_Types["CgData"];
            Assert.Equal(EbxTypeKind.Class, s_Data.Kind);
            Assert.Equal("DataContainer", s_Data.Base);
            Assert.Equal(48, s_Data.Size);
            Assert.Equal(["Speed", "Mode", "Pos", "Next", "Weights", "Any", "Modes"], s_Data.Fields.Select(p_F => p_F.Name));

            var s_Fields = s_Data.Fields.ToDictionary(p_F => p_F.Name);
            Assert.True(s_Fields["Speed"].LayoutImmutable);
            Assert.Equal((FieldType.Enum, "CgMode"), (s_Fields["Mode"].Type, s_Fields["Mode"].TypeName));
            Assert.Equal("CgVec", s_Fields["Pos"].TypeName);
            Assert.Equal("CgData", s_Fields["Next"].TypeName);
            Assert.Null(s_Fields["Any"].TypeName);
            Assert.Equal((FieldType.Array, FieldType.Float32), (s_Fields["Weights"].Type, s_Fields["Weights"].ElementType));

            // Type 0 is DataContainer, not an enum: the element names no type.
            Assert.Equal((FieldType.Enum, null), (s_Fields["Modes"].ElementType, s_Fields["Modes"].ElementTypeName));

            Assert.Equal([("CgMode_Off", 0L), ("CgMode_On", 1L)], s_Types["CgMode"].Members);
            Assert.Equal(EbxTypeKind.Struct, s_Types["CgVec"].Kind);
            Assert.Equal(EbxTypeKind.Array, s_Types["array"].Kind);
        }

        [Fact]
        public void SchemaReader_ReadsBit8OfAFieldCountFromTheAlignmentByte()
        {
            // As Hardline stores InputConceptIdentifiers: 265 members, the count's low byte (9) in the count
            // and its bit 8 in the alignment byte's top bit (4 | 0x80).
            var s_Fields = Enumerable.Range(0, 265).Select(p_I => Field($"Concept{p_I}", FieldType.Void, 0, p_I)).ToList();
            var s_Types = new List<TypeDescriptor> { Type("Concepts", FieldType.Enum, 0, 9, 0x84, 4) };

            var s_Enum = Assert.Single(new EbxSchemaReader().ReadTypes(Partition(s_Fields, s_Types))!);

            Assert.Equal(265, s_Enum.Members.Count);
            Assert.Equal(("Concept264", 264L), s_Enum.Members[^1]);
            Assert.Equal(4, s_Enum.Alignment);
        }

        [Fact]
        public void SchemaReader_RejectsOtherData()
        {
            Assert.Null(new EbxSchemaReader().ReadTypes(new byte[100]));
            Assert.Null(new EbxSchemaReader().ReadTypes([1, 2, 3]));
        }

        private static GameSchema Schema(SchemaSource p_Source, uint p_SpeedOffset, string p_NextType, params TypeSchema[] p_More) => new()
        {
            Game = "TestGame",
            Engine = "Frostbite2013_2",
            Types =
            [
                new TypeSchema
                {
                    Name = "CgData", Kind = TypeKind.Class, Module = "Test", Base = "DataContainer", Alignment = 4, Size = 44, Source = p_Source,
                    Fields =
                    [
                        new FieldSchema { Name = "Speed", Type = Primitives.Float32, Offset = p_SpeedOffset, Default = JsonValue.Create(2.5f) },
                        new FieldSchema { Name = "Next", Type = p_NextType, Offset = 32 },
                    ],
                },
                .. p_More,
            ],
        };

        [Fact]
        public void Merge_UpdatesEbxLayoutsAndKeepsWhatEbxCantKnow()
        {
            var s_Existing = Schema(SchemaSource.Ebx, 8, "CgData");
            var s_Extracted = Schema(SchemaSource.Ebx, 12, "DataContainer",
                new TypeSchema { Name = "CgNew", Kind = TypeKind.Struct, Module = "Unsorted", Alignment = 4, Size = 4, Source = SchemaSource.Ebx });
            s_Extracted.Types[0].Module = "Unsorted";
            s_Extracted.Types[0].Fields!.ForEach(p_F => p_F.Default = null);

            var s_Merge = SchemaMerge.Merge(s_Existing, s_Extracted);
            var s_Data = s_Merge.Schema.Types.Single(p_T => p_T.Name == "CgData");

            Assert.Equal(["CgData"], s_Merge.Updated);
            Assert.Equal(["CgNew"], s_Merge.Added);
            Assert.Equal(12u, s_Data.Fields![0].Offset);
            Assert.Equal(2.5f, s_Data.Fields[0].Default!.GetValue<float>());
            Assert.Equal("CgData", s_Data.Fields[1].Type);
            Assert.Equal("Test", s_Data.Module);
        }

        [Fact]
        public void Merge_MovesReflectedLayoutsToTheFileLayout()
        {
            var s_Existing = Schema(SchemaSource.Reflection, 16, "CgData",
                new TypeSchema { Name = "CgRuntimeOnly", Kind = TypeKind.Struct, Alignment = 4, Size = 4, Source = SchemaSource.Reflection },
                new TypeSchema
                {
                    Name = "CgDerived", Kind = TypeKind.Class, Base = "CgData", Size = 44, Source = SchemaSource.Reflection,
                    Overrides = new JsonObject { ["Speed"] = 3f, ["Gone"] = 1f },
                });
            s_Existing.Types[0].Fields!.Add(new FieldSchema { Name = "Gone", Type = Primitives.Float32, Offset = 20, Default = JsonValue.Create(1f) });
            var s_Extracted = Schema(SchemaSource.Ebx, 8, "DataContainer",
                new TypeSchema { Name = "CgDerived", Kind = TypeKind.Class, Base = "CgData", Size = 40, Source = SchemaSource.Ebx });
            s_Extracted.Types[0].Fields![0].Default = null;

            var s_Merge = SchemaMerge.Merge(s_Existing, s_Extracted);
            var s_Types = s_Merge.Schema.Types.ToDictionary(p_T => p_T.Name);

            Assert.Equal(["CgData", "CgDerived"], s_Merge.ToFileLayout);
            Assert.Equal(["CgRuntimeOnly"], s_Merge.RuntimeOnly);
            Assert.Empty(s_Merge.Updated);

            // EBX's layout, with the reflected default, reference class and module kept.
            var s_Data = s_Types["CgData"];
            Assert.Equal(SchemaSource.Ebx, s_Data.Source);
            Assert.Equal(["Speed", "Next"], s_Data.Fields!.Select(p_F => p_F.Name));
            Assert.Equal(8u, s_Data.Fields[0].Offset);
            Assert.Equal(2.5f, s_Data.Fields[0].Default!.GetValue<float>());
            Assert.Equal("CgData", s_Data.Fields[1].Type);
            Assert.Equal("Test", s_Data.Module);

            // The override of a field EBX doesn't have is dropped; the other stays.
            Assert.Equal(["Speed"], s_Types["CgDerived"].Overrides!.Select(p_P => p_P.Key));
            Assert.Equal(["CgDerived.Gone (override)"], s_Merge.DroppedDefaults);
            Assert.Equal(SchemaSource.Reflection, s_Types["CgRuntimeOnly"].Source);
        }

        [Fact]
        public void Comparer_ReportsLayoutDifferencesOnly()
        {
            var s_Left = Schema(SchemaSource.Reflection, 8, "CgData",
                new TypeSchema { Name = "CgMode", Kind = TypeKind.Enum, Members = [new() { Name = "A", Value = 0 }, new() { Name = "B", Value = 1 }] },
                new TypeSchema { Name = "CgGone", Kind = TypeKind.Struct });
            var s_Right = Schema(SchemaSource.Ebx, 12, "CgData",
                new TypeSchema { Name = "CgMode", Kind = TypeKind.Enum, Members = [new() { Name = "A", Value = 0 }, new() { Name = "B", Value = 2 }] });
            s_Right.Types[0].Fields![0].Default = null;
            s_Right.Types[0].Fields!.Add(new FieldSchema { Name = "Extra", Type = Primitives.Boolean, Offset = 36 });

            var s_Comparison = SchemaComparer.Compare(s_Left, s_Right);

            Assert.Equal(["CgGone"], s_Comparison.OnlyLeft);
            Assert.Equal(
                ["field Speed: offset 0x8 → 0xc", "field Extra added (Boolean at 0x24)"],
                s_Comparison.Changed.Single(p_T => p_T.Type == "CgData").Changes);
            Assert.Equal(["member B: 1 → 2"], s_Comparison.Changed.Single(p_T => p_T.Type == "CgMode").Changes);
        }

        [Fact]
        public void GameProject_ReferencesOnlyNeutralProjects()
        {
            var s_2013 = GameProject.ProjectText(new GameSchema { Game = "Havana", Engine = "Frostbite2013_2" });
            var s_2_0 = GameProject.ProjectText(new GameSchema { Game = "Venice", Engine = "Frostbite2_0" });

            Assert.Equal("RimeLib.Serialization.Havana", GameProject.ProjectName("Havana"));
            Assert.Contains("RimeLib.Serialization\\RimeLib.Serialization.csproj", s_2013);
            Assert.Contains("RimeLib.Serialization.Types\\RimeLib.Serialization.Types.csproj", s_2013);
            Assert.DoesNotContain("Frostbite", s_2013);
            Assert.DoesNotContain("Frostbite", s_2_0);
            Assert.Contains("<OutputPath>$(SolutionDir)\\bin\\$(Configuration)</OutputPath>", s_2013);
        }

        [Fact]
        public void Fb2013_2_ImportsNoModuleOfOnlySharedMathTypes()
        {
            // As extracted from EBX: the math types in Core, which a game with interfaces holds as the shared classes.
            var s_Schema = new GameSchema
            {
                Game = "TestGame", Engine = "Frostbite2013_2", Types =
                [
                    new TypeSchema { Name = "Vec3", Kind = TypeKind.Struct, Module = "Core", Alignment = 16, Size = 16,
                        Fields = [new FieldSchema { Name = "x", Type = "Float32", Offset = 0 }, new FieldSchema { Name = "y", Type = "Float32", Offset = 4 }, new FieldSchema { Name = "z", Type = "Float32", Offset = 8 }] },
                    new TypeSchema { Name = "CgPoint", Kind = TypeKind.Struct, Module = "Render", Alignment = 16, Size = 16,
                        Fields = [new FieldSchema { Name = "Position", Type = "Vec3", Offset = 0 }] },
                ],
            };
            var s_View = RimeLib.CodeGen.Shared.SharedModel.Build([s_Schema]).For("TestGame");

            var s_Files = TypeGenerator.EmitAll(s_Schema, p_Shared: s_View).ToDictionary(p_F => p_F.Path, p_F => p_F.Text);

            Assert.Equal(["CgPoint.cs"], s_Files.Keys);
            Assert.DoesNotContain("using fb.Core;", s_Files["CgPoint.cs"]);
            Assert.Contains("Types.Vec3", s_Files["CgPoint.cs"]);
        }

        [Fact]
        public void GameProject_WontReplaceAProjectItDidntGenerate()
        {
            var s_Folder = Directory.CreateTempSubdirectory("rime-codegen-").FullName;
            try
            {
                var s_Schema = new GameSchema { Game = "TestGame", Engine = "Frostbite2013_2", Types = [new TypeSchema { Name = "CgVec", Kind = TypeKind.Struct, Module = "Core", Alignment = 4, Size = 8 }] };
                var s_View = RimeLib.CodeGen.Shared.SharedModel.Build([s_Schema]).For("TestGame");

                var s_Project = GameProject.Write(s_Schema, s_View, s_Folder);
                File.WriteAllText(Path.Combine(s_Folder, "RimeLib.Serialization.TestGame", "fb", "Stale.cs"), "");
                GameProject.Write(s_Schema, s_View, s_Folder);

                Assert.Equal(["CgVec.cs"], Directory.GetFiles(Path.Combine(s_Folder, "RimeLib.Serialization.TestGame", "fb")).Select(Path.GetFileName));
                Assert.Equal(["TestGameEnums.cs", "TestGameTypeFactory.cs"],
                    Directory.GetFiles(Path.Combine(s_Folder, "RimeLib.Serialization.TestGame", "Game")).Select(Path.GetFileName).Order());

                File.WriteAllText(s_Project, "<Project />");
                Assert.Throws<System.InvalidOperationException>(() => GameProject.Write(s_Schema, s_View, s_Folder));
            }
            finally
            {
                Directory.Delete(s_Folder, true);
            }
        }
    }
}
