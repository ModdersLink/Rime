using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The partition reader and writer of one mounted game, bound once to the game's own type
    /// resolver, so everything that reads or writes a game's partitions uses that game's types.
    /// </summary>
    internal sealed class GamePartitions
    {
        private readonly EngineType m_Engine;
        private readonly IContainerTypeResolver? m_Types;
        private IPartitionConverter? m_Reader;
        private IPartitionGenerator? m_Writer;

        private GamePartitions(EngineType p_Engine, IContainerTypeResolver? p_Types)
        {
            m_Engine = p_Engine;
            m_Types = p_Types;
        }

        /// <summary>A pair with the types of the game being mounted.</summary>
        public static GamePartitions ForGame(IEngineMounter p_Mounter) => new(p_Mounter.GetEngineType(),
            GameTypes.DefaultGame(p_Mounter.GetEngineType()) == null ? null : GameTypes.Mounted(p_Mounter));

        /// <summary>The engine's own reader and writer, for output that no mounted game is bound to.</summary>
        public static GamePartitions Unbound(EngineType p_Engine) => new(p_Engine, null);

        public IPartitionConverter Reader => m_Reader ??= Bind(EngineInterfaceRegistry.Create<IPartitionConverter>(m_Engine));

        public IPartitionGenerator Writer => m_Writer ??= Bind(EngineInterfaceRegistry.Create<IPartitionGenerator>(m_Engine));

        private IPartitionConverter Bind(IPartitionConverter p_Reader) => m_Types == null ? p_Reader : p_Reader.ForGame(m_Types);

        private IPartitionGenerator Bind(IPartitionGenerator p_Writer) => m_Types == null ? p_Writer : p_Writer.ForGame(m_Types);
    }
}
