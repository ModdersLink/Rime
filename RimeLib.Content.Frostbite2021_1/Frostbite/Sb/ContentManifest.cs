using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Frostbite2021_1.Frostbite.Sb;

/// <summary>The game's layout.toc: its superbundles and the install chunks their data is split into.</summary>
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
        /// <summary>The folder of the chunk's cas files, below Data.</summary>
        [DbObjectField("installBundle")]
        public string? InstallBundle { get; set; }

        /// <summary>What cas ids name the chunk by.</summary>
        [DbObjectField("persistentIndex")]
        public int PersistentIndex { get; set; }

        /// <summary>The superbundles this chunk holds a part of, with a toc of its own in the chunk's folder.</summary>
        [DbObjectField("splitSuperbundles")]
        public SplitSuperbundle[] SplitSuperbundles { get; set; } = [];
    }

    public class InstallManifest : DbObjectSerializable
    {
        [DbObjectField("installChunks")]
        public InstallChunk[] Chunks { get; set; } = [];
    }

    [DbObjectField("superBundles")]
    public SuperbundleName[] Superbundles { get; set; } = [];

    [DbObjectField("installManifest")]
    public InstallManifest Install { get; set; } = new();
}
