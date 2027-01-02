using System.Buffers.Binary;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Db;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Building;

/// <summary>A layout.toc, to add what was built to: the superbundle and, in games that list them, the cas files.</summary>
internal sealed class LayoutUpdate
{
    private const string c_CasFiles = "layeredInstallChunkFiles";

    private DbObject m_Layout;

    public LayoutUpdate(string p_Path)
    {
        using var s_File = new RimeReader(new MemoryStream(File.ReadAllBytes(p_Path), false));
        FileObfuscation.Deserialize(s_File, out var s_Reader, out _, true);
        m_Layout = new DbObject(s_Reader);
    }

    /// <summary>Whether the game lists its cas files. If so, it has to be told about new ones.</summary>
    public bool ListsCasFiles => Root.TryGetElement(c_CasFiles, out _);

    public IReadOnlyList<CasFileId> CasFiles => Root.TryGetElement(c_CasFiles, out var s_Files)
        ? ((byte[])s_Files.Value).Chunk(sizeof(ulong)).Select(p_Id => CasFileId.FromDetailed(BinaryPrimitives.ReadUInt64LittleEndian(p_Id))).ToArray()
        : [];

    private DbObject Root => (DbObject)m_Layout[0].Value;

    public void AddCasFiles(IEnumerable<CasFileId> p_Files)
    {
        // Sorted by their values
        var s_Ids = CasFiles.Concat(p_Files).Select(p_File => p_File.ToDetailed()).Distinct().Order().ToArray();
        var s_Data = new byte[s_Ids.Length * sizeof(ulong)];
        for (var i = 0; i < s_Ids.Length; ++i)
            BinaryPrimitives.WriteUInt64LittleEndian(s_Data.AsSpan(i * sizeof(ulong)), s_Ids[i]);

        m_Layout = WithRoot(Replace(Root, c_CasFiles, new DbObjectElement(c_CasFiles, s_Data)));
    }

    /// <summary>Lists a superbundle, unless it is.</summary>
    /// <param name="p_Package">The folder of the install package it is in.</param>
    public void AddSuperbundle(string p_Name, string p_Package)
    {
        const string c_Superbundles = "superBundles";
        const string c_Name = "name";
        const string c_Manifest = "installManifest";
        const string c_Packages = "installChunks";
        const string c_Folder = "installBundle";
        const string c_PackageSuperbundles = "superbundles";

        var s_Superbundles = (DbObject)Root[c_Superbundles].Value;
        if (s_Superbundles.Any(p_Element => IsSame(((DbObject)p_Element.Value)[c_Name].Value, p_Name)))
            return;

        var s_Superbundle = new DbObject();
        s_Superbundle.AddElement(new DbObjectElement(c_Name, p_Name));

        var s_Install = (DbObject)Root[c_Manifest].Value;
        var s_Packages = new DbObject();

        foreach (var s_Element in (DbObject)s_Install[c_Packages].Value)
        {
            var s_Package = (DbObject)s_Element.Value;
            if (!s_Package.TryGetElement(c_Folder, out var s_Folder) || !IsSame(s_Folder.Value, p_Package))
            {
                s_Packages.AddElement(s_Element);
                continue;
            }

            var s_Names = s_Package.TryGetElement(c_PackageSuperbundles, out var s_Listed) ? (DbObject)s_Listed.Value : new DbObject();
            s_Packages.AddElement(new DbObjectElement(Replace(s_Package, c_PackageSuperbundles,
                new DbObjectElement(c_PackageSuperbundles, With(s_Names, new DbObjectElement("", p_Name)), true))));
        }

        var s_Root = Replace(Root, c_Superbundles, new DbObjectElement(c_Superbundles, With(s_Superbundles, new DbObjectElement(s_Superbundle)), true));
        m_Layout = WithRoot(Replace(s_Root, c_Manifest, new DbObjectElement(c_Manifest, Replace(s_Install, c_Packages, new DbObjectElement(c_Packages, s_Packages, true)))));
    }

    /// <summary>Writes it without a valid signature.</summary>
    public void Write(string p_Path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(p_Path)!);
        using var s_Writer = new RimeWriter(File.Create(p_Path));
        FileObfuscation.Serialize(s_Writer, m_Layout.Serialize());
    }

    private static bool IsSame(object p_Value, string p_Name) => string.Equals(p_Value as string, p_Name, StringComparison.OrdinalIgnoreCase);

    private static DbObject WithRoot(DbObject p_Root)
    {
        var s_Layout = new DbObject();
        s_Layout.AddElement(new DbObjectElement(p_Root));
        return s_Layout;
    }

    private static DbObject With(DbObject p_List, DbObjectElement p_Element)
    {
        var s_List = new DbObject();
        foreach (var s_Element in p_List)
            s_List.AddElement(s_Element);
        s_List.AddElement(p_Element);
        return s_List;
    }

    private static DbObject Replace(DbObject p_Object, string p_Name, DbObjectElement p_Element)
    {
        var s_Object = new DbObject();
        foreach (var s_Element in p_Object)
            s_Object.AddElement(s_Element.FieldName == p_Name ? p_Element : s_Element);
        s_Object.AddElement(p_Element); // Does nothing if it was there
        return s_Object;
    }
}
