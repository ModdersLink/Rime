namespace RimeLib.Terrain.Frostbite2_0;

/// <summary>The engine's RasterTreeBuildMode: which built nodes stay in the tree and which stream.</summary>
public enum BuildMode { InlinePersistentStreamRest = 0, InlinePersistentRemoveRest = 1, InlineAll = 2 }

/// <summary>The engine's RasterNodeUsage of a raster quadtree node.</summary>
public enum NodeUsage { Default = 0, Disabled = 1, Persistent = 2, PersistentDedicatedServer = 3, Skipped = 4 }
