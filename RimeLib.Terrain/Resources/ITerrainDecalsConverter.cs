using System.Collections.Generic;
using RimeLib.IO;

namespace RimeLib.Terrain.Resources
{
    /// <summary>
    /// Per-engine (de)serializer for the TerrainDecals (.decals) resource. Resolved via
    /// <see cref="EngineInterfaceRegistry"/> by engine type, like the other resource converters.
    /// Reading a resource and writing it straight back is byte-identical to the original.
    /// </summary>
    public interface ITerrainDecalsConverter : IEngineInterface
    {
        TerrainDecalsResource Read(RimeReader p_Reader);
        void Write(RimeWriter p_Writer, TerrainDecalsResource p_Decals);

        /// <summary>
        /// A 2d or 3d block's vertices and its triangle indices into them, or null for a block whose vertices this
        /// engine lays out otherwise: water, or tangent space.
        /// </summary>
        (List<DecalVertex> Vertices, List<uint> Indices)? BlockGeometry(DecalGeometry p_Geometry, DecalBlock p_Block, DecalGeometryKind p_Kind);
    }
}
