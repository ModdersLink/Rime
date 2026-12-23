using System.Collections.Generic;
using RimeLib.Cmd.Commands.Base;
using RimeLib.Content.Mounting;

namespace RimeLib.Cmd.Contexts
{
    public class BaseContext : ExecutionContext
    {
        private int m_LastMounterId;
        private readonly Dictionary<int, IEngineMounter> m_Mounters = new Dictionary<int, IEngineMounter>();
        private readonly Dictionary<IEngineMounter, GamePartitions> m_Partitions = new(ReferenceEqualityComparer.Instance);

        /// <summary>The targets that select_target keeps mounted, the last selected at the end: the key of each and the id of its mounted game.</summary>
        internal List<(string Key, int Id)> Targets { get; } = new();

        public BaseContext()
        {
            RegisterCommand<MountGameCommand>();
            RegisterCommand<DismountGameCommand>();
            RegisterCommand<ListGamesCommand>();
            RegisterCommand<SelectGameCommand>();
            RegisterCommand<ListMaterialNodesCommand>();
            RegisterCommand<WriteTypescriptCommand>();
            RegisterCommand<BuildSbCommand>();
            RegisterCommand<BuildLevelCommand>();
            RegisterCommand<PortLevelCommand>();
            RegisterCommand<GenerateLevelCommand>();
        }

        public override string GetShortDescription()
        {
            return $"{m_Mounters.Count} game{(m_Mounters.Count == 1 ? "" : "s")} mounted";
        }

        public override string GetLongDescription()
        {
            return $"Rime - {m_Mounters.Count} game{(m_Mounters.Count == 1 ? "" : "s")} currently mounted";
        }

        internal IReadOnlyDictionary<int, IEngineMounter> GetMounters()
        {
            return m_Mounters;
        }

        public int RegisterMounter(IEngineMounter p_Mounter)
        {
            var s_Id = ++m_LastMounterId;
            m_Mounters[s_Id] = p_Mounter;
            m_Partitions[p_Mounter] = GamePartitions.ForGame(p_Mounter.GetEngineType());
            return s_Id;
        }

        internal void DeregisterMounter(int p_Id)
        {
            if (m_Mounters.Remove(p_Id, out var s_Mounter))
                m_Partitions.Remove(s_Mounter);
        }

        /// <summary>The partition reader and writer bound to a mounted game.</summary>
        internal GamePartitions PartitionsOf(IEngineMounter p_Mounter) => m_Partitions[p_Mounter];

        internal bool TryGetMounterById(int p_Id, out IEngineMounter? p_Mounter)
        {
            return m_Mounters.TryGetValue(p_Id, out p_Mounter);
        }
    }
}
