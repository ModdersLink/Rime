using RimeLib.Content.Mounting;

namespace RimeLib.Havok
{
    public interface IHavokConverter : IEngineInterface
    {
        IEnumerable<hkpTransform> GetTransforms(IResourceObject p_Resource, IEngineMounter p_Mounter);

        /// <summary>
        /// Every collision shape in a HavokPhysicsData resource and its Frostbite wrapper, read in one
        /// pass. The wrapper omits padding, water header slots and relocations, so rewriting the
        /// packfiles still needs the original bytes.
        /// </summary>
        HavokCollision ReadCollision(byte[] p_Resource);
    }
}
