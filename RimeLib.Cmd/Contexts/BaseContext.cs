using System;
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

        /// <summary>Inspections with a selection, builds without one and new levels, which need the whole game, take turns.</summary>
        private const int c_KeptGames = 3;

        /// <summary>The games kept mounted, the last used at the end: the key of each and the id of its mounter.</summary>
        private readonly List<(string Key, int Id)> m_Kept = new();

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

        /// <summary>The mounted game of this key and its id. It is mounted if it is not one of those last used.</summary>
        internal (IEngineMounter Mounter, int Id) Kept(string p_Key, Func<IEngineMounter> p_Mount)
        {
            m_Kept.RemoveAll(p_Game => !m_Mounters.ContainsKey(p_Game.Id));

            int s_Id;
            if (m_Kept.FindIndex(p_Game => p_Game.Key == p_Key) is >= 0 and var s_Index)
            {
                s_Id = m_Kept[s_Index].Id;
                m_Kept.RemoveAt(s_Index);
            }
            else
            {
                if (m_Kept.Count == c_KeptGames)
                {
                    DeregisterMounter(m_Kept[0].Id);
                    m_Kept.RemoveAt(0);
                }

                s_Id = RegisterMounter(p_Mount());
            }

            m_Kept.Add((p_Key, s_Id));
            return (m_Mounters[s_Id], s_Id);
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
