using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>The game's layout.toc: its superbundles and the install packages their data is split into.</summary>
public class ContentManifest : DbObjectSerializable
{
    public class SuperbundleName : DbObjectSerializable
    {
        [DbObjectField("name")]
        public string Name { get; set; } = "";
    }

    public class SplitSuperbundle : DbObjectSerializable
    {
        [DbObjectField("superbundle")]
        public string Name { get; set; } = "";
    }

    public class InstallChunk : DbObjectSerializable
    {
        /// <summary>The folder of the package's cas files, below Data.</summary>
        [DbObjectField("installBundle")]
        public string? InstallBundle { get; set; }

        /// <summary>What tocs name the package by: a small number or, in later games, a hash. Before 2021.1 they count the packages.</summary>
        [DbObjectField("persistentIndex")]
        public int? PersistentIndex { get; set; }

        /// <summary>The superbundles this package holds a part of, with a toc of its own in the package's folder.</summary>
        [DbObjectField("splitSuperbundles")]
        public SplitSuperbundle[] SplitSuperbundles { get; set; } = [];
    }

    public class InstallManifest : DbObjectSerializable
    {
        [DbObjectField("installChunks")]
        public InstallChunk[] Chunks { get; set; } = [];
    }

    /// <summary>Where the list of all bundles is stored, in the games that have one instead of tocs.</summary>
    public class ManifestLocation : DbObjectSerializable
    {
        [DbObjectField("file")]
        public int File { get; set; }

        [DbObjectField("offset")]
        public int Offset { get; set; }

        [DbObjectField("size")]
        public int Size { get; set; }
    }

    [DbObjectField("superBundles")]
    public SuperbundleName[] Superbundles { get; set; } = [];

    [DbObjectField("installManifest")]
    public InstallManifest Install { get; set; } = new();

    [DbObjectField("manifest")]
    public ManifestLocation? Manifest { get; set; }
}
