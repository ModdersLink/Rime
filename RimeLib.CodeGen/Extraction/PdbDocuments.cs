using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace RimeLib.CodeGen.Extraction;

/// <summary>Reads an assembly's portable PDB (next to it) for the source file of each method.</summary>
internal static class PdbDocuments
{
    /// <summary>By method metadata token, the path of the source file it was compiled from. Empty without a PDB.</summary>
    public static Dictionary<int, string> ByMethodToken(Assembly p_Assembly)
    {
        var s_Result = new Dictionary<int, string>();
        var s_Pdb = Path.ChangeExtension(p_Assembly.Location, ".pdb");

        if (string.IsNullOrEmpty(p_Assembly.Location) || !File.Exists(s_Pdb))
            return s_Result;

        using var s_Stream = File.OpenRead(s_Pdb);
        using var s_Provider = MetadataReaderProvider.FromPortablePdbStream(s_Stream);
        var s_Reader = s_Provider.GetMetadataReader();

        foreach (var s_Handle in s_Reader.MethodDebugInformation)
        {
            var s_Info = s_Reader.GetMethodDebugInformation(s_Handle);
            if (s_Info.Document.IsNil)
                continue;

            var s_Document = s_Reader.GetDocument(s_Info.Document);
            s_Result[MetadataTokens.GetToken(s_Handle.ToDefinitionHandle())] = s_Reader.GetString(s_Document.Name);
        }

        return s_Result;
    }
}
