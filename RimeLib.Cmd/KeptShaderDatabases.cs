using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using RimeLib.Content.Building;
using RimeLib.Frostbite;
using RimeLib.Shader;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The steps that write a level's shader database, each result kept across runs with what it logged: most changes to a
    /// level leave its shaders as they were.
    /// </summary>
    internal static class KeptShaderDatabases
    {
        private const string c_Kind = "shader-databases";

        /// <summary>In place of a result's length: it would have had more solutions than a database numbers.</summary>
        private const int c_TooMany = -1;

        /// <summary>A database to read, and what it is found by: its name in a game as installed, or its bytes.</summary>
        public sealed record Source(IReadableObject Data, Action<BinaryWriter> Identity)
        {
            public static Source Of(byte[] p_Data)
            {
                var s_Hash = SHA1.HashData(p_Data);
                return new(new MemoryObject(p_Data), p_Writer => p_Writer.Write(s_Hash));
            }

            public static Source Of(ShaderDatabaseIndex p_Index, string p_Name, IReadableObject p_Data) => new(p_Data, p_Writer =>
            {
                p_Writer.Write(p_Index.Identity(p_Name));
                p_Writer.Write(p_Name.ToLowerInvariant());
            });
        }

        /// <summary>
        /// <see cref="IShaderDatabaseBuilder.Build"/>. A superbundle that does not refer to the game gets no pixel program of it.
        /// </summary>
        public static byte[] Build(IShaderDatabaseBuilder p_Builder, IReadOnlyCollection<Source> p_Sources, IReadOnlyCollection<string> p_Shaders, bool p_AllSolutions,
            bool p_RefersToGame, TextWriter p_Log, out List<string> p_Missing)
        {
            var s_Result = Kept(p_Builder, p_Writer =>
            {
                p_Writer.Write("merge");
                Sources(p_Writer, p_Sources);
                Strings(p_Writer, p_Shaders);
                p_Writer.Write(p_AllSolutions);
                p_Writer.Write(p_RefersToGame);
            }, p_To =>
            {
                var s_Data = p_Builder.Build(p_Sources.Select(p_S => p_S.Data), p_Shaders, p_AllSolutions, p_To, out var s_Missing);
                return (p_RefersToGame ? s_Data : p_Builder.ReplacePrograms(new MemoryObject(s_Data)), s_Missing);
            }, p_Log);
            p_Missing = s_Result.Missing;
            return s_Result.Data;
        }

        /// <summary><see cref="GroundShaders.Join"/>.</summary>
        public static byte[] JoinGround(ISurfaceCodec p_Codec, Source p_Source, IReadOnlyCollection<string> p_Shaders, TextWriter p_Log) =>
            Kept(p_Codec, p_Writer =>
            {
                p_Writer.Write("ground");
                // The file is named by the build of the codec, which does not use GroundShaders.
                p_Writer.Write(typeof(GroundShaders).Assembly.ManifestModule.ModuleVersionId.ToByteArray());
                Sources(p_Writer, [p_Source]);
                Strings(p_Writer, p_Shaders);
            }, _ => (GroundShaders.Join(p_Codec, p_Source.Data.ReadAll(), p_Shaders), []), p_Log).Data;

        /// <summary><see cref="IShaderDatabaseConverter.Convert"/>, with names moved from one prefix to another.</summary>
        public static byte[] Convert(IShaderDatabaseConverter p_Converter, Source p_Source, IReadOnlyDictionary<uint, ConvertedShader> p_Shaders, Source p_Template,
            EngineType p_Target, (string From, string To)? p_Move, Func<string, string> p_MoveName, TextWriter p_Log) =>
            Kept(p_Converter, p_Writer =>
            {
                p_Writer.Write("convert");
                Sources(p_Writer, [p_Source, p_Template]);
                Target(p_Writer, p_Target, p_Move);
                p_Writer.Write(p_Shaders.Count);
                foreach (var (s_Key, s_Shader) in p_Shaders)
                {
                    p_Writer.Write(s_Key);
                    p_Writer.Write(s_Shader.Name);
                    p_Writer.Write(s_Shader.TemplateKey);
                }
            }, p_To => (p_Converter.Convert(p_Source.Data, p_Shaders, p_Template.Data, p_Target, p_MoveName, p_To), []), p_Log).Data;

        /// <summary><see cref="IShaderDatabaseConverter.ConvertTranslated"/>, with names moved from one prefix to another.</summary>
        public static byte[] ConvertTranslated(IShaderDatabaseConverter p_Converter, SharedDatabases p_Databases, Source p_Source, IReadOnlyList<TranslatedShader> p_Shaders, Source p_Template,
            EngineType p_Target, (string From, string To)? p_Move, Func<string, string> p_MoveName, TextWriter p_Log, IReadOnlyCollection<Source> p_MoreTemplates,
            IReadOnlySet<uint> p_Used) =>
            Kept(p_Converter, p_Writer =>
            {
                p_Writer.Write("translated");
                Sources(p_Writer, [p_Source, p_Template, .. p_MoreTemplates]);
                Target(p_Writer, p_Target, p_Move);
                p_Writer.Write(p_Used.Count);
                foreach (var s_Declaration in p_Used.Order())
                    p_Writer.Write(s_Declaration);
                p_Writer.Write(p_Shaders.Count);
                foreach (var s_Shader in p_Shaders)
                    Write(p_Writer, s_Shader);
            }, p_To => (p_Converter.ConvertTranslated(p_Databases, p_Source.Data, p_Shaders, p_Template.Data, p_Target, p_MoveName, p_To,
                p_MoreTemplates.Select(p_S => p_S.Data), p_Used.Contains), []), p_Log).Data;

        private static void Write(BinaryWriter p_Writer, TranslatedShader p_Shader)
        {
            p_Writer.Write(p_Shader.Name);
            p_Writer.Write(p_Shader.SourceKey);
            p_Writer.Write(p_Shader.SourceSolution);
            p_Writer.Write(p_Shader.TemplateKey);
            p_Writer.Write(p_Shader.RenderPath);
            p_Writer.Write(p_Shader.Pixels.Count);
            foreach (var (s_Solution, s_Pixel) in p_Shader.Pixels)
            {
                p_Writer.Write(s_Solution);
                s_Pixel.Write(p_Writer);
            }

            p_Writer.Write(p_Shader.Draws?.Count ?? -1);
            foreach (var s_Declaration in p_Shader.Draws?.Order() ?? Enumerable.Empty<uint>())
                p_Writer.Write(s_Declaration);

            p_Writer.Write(p_Shader.Lightmapped?.Count ?? -1);
            foreach (var (s_Target, s_Pixel) in p_Shader.Lightmapped ?? [])
            {
                Bytes(p_Writer, s_Target);
                s_Pixel.Write(p_Writer);
            }
        }

        private static (byte[] Data, List<string> Missing) Kept(object p_Code, Action<BinaryWriter> p_Inputs, Func<TextWriter, (byte[] Data, List<string> Missing)> p_Make, TextWriter p_Log)
        {
            using var s_Results = new KeptResults(c_Kind, p_Code.GetType());
            using var s_Reader = new BinaryReader(new MemoryStream(Unpacked(s_Results.Get(KeptResults.Inputs(p_Writer =>
            {
                p_Writer.Write(KeptResults.TypesOf(p_Code));
                p_Inputs(p_Writer);
            }), () =>
            {
                var s_Log = new StringWriter();
                byte[] s_Data;
                List<string> s_Missing;
                try
                {
                    (s_Data, s_Missing) = p_Make(s_Log);
                }
                catch (TooManySolutionsException)
                {
                    // Kept as well: finding out takes as long as making one.
                    return Packed(BitConverter.GetBytes(c_TooMany));
                }

                return Packed(KeptResults.Inputs(p_Writer =>
                {
                    Bytes(p_Writer, s_Data);
                    Strings(p_Writer, s_Missing);
                    p_Writer.Write(s_Log.ToString());
                }));
            }))));
            var s_Length = s_Reader.ReadInt32();
            if (s_Length == c_TooMany)
                throw new TooManySolutionsException();

            var s_Result = (s_Reader.ReadBytes(s_Length), Enumerable.Range(0, s_Reader.ReadInt32()).Select(_ => s_Reader.ReadString()).ToList());
            p_Log.Write(s_Reader.ReadString());
            return s_Result;
        }

        // A level's database is hundreds of megabytes that repeat a lot.
        private static byte[] Packed(byte[] p_Data)
        {
            using var s_Stream = new MemoryStream();
            s_Stream.Write(BitConverter.GetBytes(p_Data.Length));
            using (var s_Packing = new DeflateStream(s_Stream, CompressionLevel.Fastest, true))
                s_Packing.Write(p_Data);
            return s_Stream.ToArray();
        }

        private static byte[] Unpacked(byte[] p_Data)
        {
            var s_Data = new byte[BitConverter.ToInt32(p_Data)];
            using var s_Unpacking = new DeflateStream(new MemoryStream(p_Data, sizeof(int), p_Data.Length - sizeof(int)), CompressionMode.Decompress);
            s_Unpacking.ReadExactly(s_Data);
            return s_Data;
        }

        private static void Sources(BinaryWriter p_Writer, IReadOnlyCollection<Source> p_Sources)
        {
            p_Writer.Write(p_Sources.Count);
            foreach (var s_Source in p_Sources)
                s_Source.Identity(p_Writer);
        }

        private static void Target(BinaryWriter p_Writer, EngineType p_Target, (string From, string To)? p_Move)
        {
            p_Writer.Write(p_Target.ToString());
            Strings(p_Writer, p_Move is var (s_From, s_To) ? [s_From, s_To] : []);
        }

        private static void Bytes(BinaryWriter p_Writer, byte[] p_Data)
        {
            p_Writer.Write(p_Data.Length);
            p_Writer.Write(p_Data);
        }

        private static void Strings(BinaryWriter p_Writer, IReadOnlyCollection<string> p_Strings)
        {
            p_Writer.Write(p_Strings.Count);
            foreach (var s_String in p_Strings)
                p_Writer.Write(s_String);
        }
    }
}
