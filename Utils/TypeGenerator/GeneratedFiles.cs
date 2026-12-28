using System.Text;

namespace TypeGenerator;

/// <summary>
/// Generated source files by name, unique on file systems that ignore case.
/// </summary>
internal sealed class GeneratedFiles
{
    private readonly Dictionary<string, string> m_Files = new(StringComparer.OrdinalIgnoreCase);

    public int Count => m_Files.Count;

    public void Add(string p_TypeName, string p_FileName, string p_Contents)
    {
        var s_FileName = p_FileName;

        for (var i = 2; !m_Files.TryAdd(s_FileName + ".cs", p_Contents); ++i)
            s_FileName = $"{p_FileName}.{i}";

        if (s_FileName != p_FileName)
            Report.Add("Name", $"'{p_TypeName}' is written to '{s_FileName}.cs', since another type uses '{p_FileName}.cs'.");
    }

    public async Task Write(string p_Directory)
    {
        Directory.CreateDirectory(p_Directory);

        foreach (var (s_FileName, s_Contents) in m_Files)
            await File.WriteAllTextAsync(Path.Combine(p_Directory, s_FileName), s_Contents);
    }

    public static void AppendHeader(StringBuilder p_Builder, string p_Namespace)
    {
        p_Builder.AppendLine("///////////////////////////////////////////////////////////////");
        p_Builder.AppendLine("//                                                           //");
        p_Builder.AppendLine("// This is an automatically generated file.                  //");
        p_Builder.AppendLine("// Do *NOT* modify unless you really know what you're doing. //");
        p_Builder.AppendLine("//                                                           //");
        p_Builder.AppendLine("///////////////////////////////////////////////////////////////");
        p_Builder.AppendLine();
        // Aliases, since the games have types named like almost anything these namespaces hold
        p_Builder.AppendLine("using System.Collections.Generic;");
        p_Builder.AppendLine("using RimeLib.Serialization;");
        p_Builder.AppendLine("using Attr = RimeLib.Serialization.Attributes;");
        p_Builder.AppendLine("using Core = RimeLib.Frostbite.Core;");
        p_Builder.AppendLine("using Rime = RimeLib.Serialization.Shared;");
        p_Builder.AppendLine($"using Shared = {InterfaceGenerator.c_TypesNamespace};");
        p_Builder.AppendLine();
        p_Builder.AppendLine($"namespace {p_Namespace};");
        p_Builder.AppendLine();
    }
}
