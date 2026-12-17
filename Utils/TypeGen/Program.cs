using RimeLib.CodeGen.Emit;

// TypeGen <schemas folder> <output folder>: what RimeREPL's generate_types does, without RimeREPL, which needs
// the generated types to build. See PLAN_MULTIGAME.md.
if (args.Length != 2 || !Directory.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: TypeGen <schemas folder> <output folder>");
    Console.Error.WriteLine("Writes RimeLib.Serialization.Types/Generated and each RimeLib.Serialization.<Game>/ under the output folder;");
    Console.Error.WriteLine("copy them next to the solution, then build there.");
    return 1;
}

try
{
    TypesGeneration.Run(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), Console.Out);
    return 0;
}
catch (Exception s_Exception) when (s_Exception is IOException or System.Text.Json.JsonException or InvalidDataException or NotSupportedException or InvalidOperationException)
{
    Console.Error.WriteLine($"Could not generate the types: {s_Exception.Message}");
    return 1;
}
