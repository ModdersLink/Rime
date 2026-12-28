using CommandLine;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using System.Reflection;
using RimeLib;
using RimeLib.Texture.Images;

namespace TextureExtractor;

internal class Program
{
    public class Options
    {
        [Option('q', "quiet", Required = false, Default = false, HelpText = "Suppress console output")]
        public bool Quiet { get; set; } = false;

        [Option("sliceCount", Default = (short)1, Required = false, HelpText = "For Cube/2DArray textures set the slice count")]
        public short SliceCount { get; set; } = (short)1;

        [Option("textureName", Default = "", Required = false, HelpText = "Texture name (resource hash lookup)")]
        public string TextureName { get; set; } = string.Empty;

        [Option("textureGroup", Default = "Default", Required = false, HelpText = "Texture group name")]
        public string TextureGroup { get; set; } = "Default";

        [Option("mipMapBaseIndex", Default = (byte)1, Required = false, HelpText = "A mip map base index (Default: 0, Max: 14)")]
        public byte MipMapBaseIndex { get; set; } = 1;

        [Value(0, MetaName = "gamePath", Required = true, HelpText = "Path to game files")]
        public string GamePath { get; set; } = string.Empty;

        [Value(1, MetaName = "engineType", Required = true, HelpText = "The engine type of the game")]
        public EngineType EngineType { get; set; }

        [Value(2, MetaName = "inputImage", Required = true, HelpText = "Input *.dds image format")]
        public string InputImage { get; set; } = string.Empty;
    }

    private static void LoadEngineAssemblies(Options p_Options)
    {
        Func<string, bool> s_Load = (p_Assembly) =>
        {
            try
            {
                Assembly.Load(p_Assembly);
                return true;
            }
            catch
            {
                if (!p_Options.Quiet)
                    Console.WriteLine($"Failed to load supporting engine assembly ({p_Assembly}.dll). This means that the engine is not supported or that you are missing required files.");

                Environment.Exit(1);
            }
            return false;
        };


        if (!p_Options.Quiet)
            Console.WriteLine("Loading engine support assemblies.");

        s_Load("RimeLib.Content." + p_Options.EngineType);
        s_Load("RimeLib.Texture." + p_Options.EngineType);
    }

    static void Main(string[] p_Args)
    {
        Parser.Default.ParseArguments<Options>(p_Args).WithParsed(p_Options =>
        {
            LoadEngineAssemblies(p_Options);
            BuildImageSuperbundle(p_Options);

            Console.WriteLine("Textures successfully extracted. Press any key to exit...");
            Console.ReadKey();
        }).WithNotParsed(p_Err => { Environment.Exit(1); });
    }

    static async void BuildImageSuperbundle(Options p_Options)
    {
        if (!File.Exists(p_Options.InputImage))
        {
            Console.WriteLine($"ERR: Input image {p_Options.InputImage} not found.");
            return;
        }

        var s_Image = ImageImport.DecodeDds(File.ReadAllBytes(p_Options.InputImage));
        s_Image.Options = TextureOptions.Streaming;
        s_Image.Group = p_Options.TextureGroup;

        // Textures must always be compressed so set the flag in the GUID.
        var s_ChunkId = new GUID(Guid.NewGuid());
        s_ChunkId.SetCompressionFlag(true);
        s_Image.ChunkId = s_ChunkId;

        var s_Resource = EngineInterfaceRegistry.Create<ITextureCodec>(p_Options.EngineType).Encode(s_Image, p_Options.TextureName);

        File.WriteAllBytes($"{p_Options.InputImage}.DxTexture", s_Resource.Header);
        File.WriteAllBytes($"{p_Options.InputImage}.{s_ChunkId}.chunk", s_Resource.Chunk);
    }
}