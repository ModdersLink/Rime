namespace RimeLib.Havok
{
    /// <summary>
    /// One part of a vehicle: where it stands, and in its own space its box and what bullets hit. Material is the part of
    /// the base whose physical material it has.
    /// </summary>
    public sealed record hkpVehiclePart(System.Numerics.Vector3 Place, System.Numerics.Vector3 Min, System.Numerics.Vector3 Max, hkpCollisionShape Shape, int Material);

    /// <summary>An engine's physics resources as objects of its Havok version, which Rime can write packfiles of.</summary>
    public interface IHavokObjectModel : IEngineInterface
    {
        /// <summary>
        /// The physics resource with both packfiles written again from their objects: what checks the
        /// object model against the game's own files.
        /// </summary>
        /// <exception cref="System.NotSupportedException">A packfile holds a class that is not modelled.</exception>
        byte[] Rewrite(byte[] p_Resource);

        /// <summary>
        /// The physics resource with both packfiles built in this engine's Havok from the shapes, its
        /// Frostbite header kept: how another engine's physics is carried over.
        /// </summary>
        /// <exception cref="System.NotSupportedException">A shape has no counterpart in this engine's Havok.</exception>
        /// <param name="p_Hinge">What hangs the body on the world, if anything does.</param>
        /// <param name="p_PartList">Whether the shape is a list with each part at its index, as a debris cluster's is.</param>
        /// <exception cref="System.IO.InvalidDataException">The shapes of a part list are not of each of the resource's parts.</exception>
        byte[] Rewrite(byte[] p_Resource, System.Collections.Generic.IReadOnlyList<hkpCollisionShape> p_Shapes, hkpHinge? p_Hinge = null, bool p_PartList = false);

        /// <summary>
        /// The physics resource, its packfiles as they are, with the header of one that lacks the parts given; for
        /// <see cref="Rewrite(byte[], System.Collections.Generic.IReadOnlyList{hkpCollisionShape}, hkpHinge, bool)"/> with the shapes
        /// <see cref="hkpShapeInstance.Without"/> them.
        /// </summary>
        byte[] WithoutParts(byte[] p_Resource, System.Collections.Generic.IReadOnlyList<(int First, int Count)> p_Parts);

        /// <summary>
        /// The physics resource as one whose shapes were built at a scale: its header names the scale, and the bounds in it
        /// stay those of the unscaled object, as in BF3's own.
        /// </summary>
        byte[] WithScale(byte[] p_Resource, float p_Scale);

        /// <summary>
        /// A physics resource with the shapes as its collision: what an authored model's ordinary collision is made into.
        /// Each part has its bounds and a material of its own, as this engine packs one. A shape's user data and material
        /// are the number of its part.
        /// </summary>
        /// <exception cref="System.IO.InvalidDataException">A shape cannot be written.</exception>
        byte[] Write(System.Collections.Generic.IReadOnlyList<hkpCollisionShape> p_Shapes,
            System.Collections.Generic.IReadOnlyList<(System.Numerics.Vector3 Min, System.Numerics.Vector3 Max)> p_Bounds,
            System.Collections.Generic.IReadOnlyList<uint> p_Materials);

        /// <summary>
        /// The physics resource of a vehicle: what it drives and collides with, and its parts in the order of their numbers.
        /// The physical materials and the order of the two are those of the base.
        /// </summary>
        byte[] WriteVehicle(byte[] p_Base, System.Collections.Generic.IReadOnlyList<hkpCollisionShape> p_Body, System.Collections.Generic.IReadOnlyList<hkpVehiclePart> p_Parts);

        /// <summary>Where the parts of a resource stand, in the order of their numbers.</summary>
        System.Collections.Generic.IReadOnlyList<System.Numerics.Vector3> PartPlaces(byte[] p_Resource);

        /// <summary>
        /// The same of a model whose parts can go one by one. The user data of a shape is the number of its part, and its material
        /// the index of one of the given materials.
        /// </summary>
        /// <param name="p_Parts">The box around each part, and the index of its material.</param>
        /// <param name="p_Materials">The materials, as this engine packs them.</param>
        /// <exception cref="System.IO.InvalidDataException">A shape cannot be written.</exception>
        byte[] Write(System.Collections.Generic.IReadOnlyList<hkpCollisionShape> p_Shapes,
            System.Collections.Generic.IReadOnlyList<(System.Numerics.Vector3 Min, System.Numerics.Vector3 Max, byte Material)> p_Parts, System.Collections.Generic.IReadOnlyList<uint> p_Materials);

        /// <summary>The physics resource of a level stretch of water between two corners at the height of its surface.</summary>
        /// <param name="p_Material">Its material, as this engine packs one.</param>
        byte[] WriteWater(System.Numerics.Vector3 p_Min, System.Numerics.Vector3 p_Max, uint p_Material);

        /// <summary>The physics resource of water whose surface is made of triangles that face up, three corners each.</summary>
        byte[] WriteWater(System.Collections.Generic.IReadOnlyList<System.Numerics.Vector3> p_Corners, uint p_Material);

        /// <summary>The collision leaves of a resource <see cref="Write"/> made, read from both packfiles, which must agree.</summary>
        /// <exception cref="System.NotSupportedException">A packfile holds a shape the leaf reader does not cover.</exception>
        /// <exception cref="System.IO.InvalidDataException">The two packfiles read back differently.</exception>
        System.Collections.Generic.IReadOnlyList<hkpCollisionShape> Leaves(byte[] p_Resource);

        /// <summary>What the game calls the physics resource of an asset.</summary>
        string ResourceName(string p_Asset);

        /// <summary>The meta a physics resource ships with: the sizes of its parts, which the loader reads them by.</summary>
        byte[] Meta(byte[] p_Resource);

        /// <summary>
        /// Queries each MOPP in the resource with the bounds of each child or triangle it is over, and
        /// a MOPP Rime builds over the same ones: each query has to find its key. What it could not
        /// find, and how many trees it queried.
        /// </summary>
        System.Collections.Generic.IReadOnlyList<string> CheckMopps(byte[] p_Resource, out int p_Trees);
    }
}
