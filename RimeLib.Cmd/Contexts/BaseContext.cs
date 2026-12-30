using System;
using System.Collections.Generic;
using RimeLib.Cmd.Commands.Base;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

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

        /// <summary>Objects that an editor shows together come from about six levels. Each one takes 50 to 80 MB.</summary>
        private const int c_KeptObjectGames = 6;

        private readonly List<(string Key, int Id)> m_KeptObjectGames = new();

        public BaseContext()
        {
            RegisterCommand<MountGameCommand>();
            RegisterCommand<DismountGameCommand>();
            RegisterCommand<ListGamesCommand>();
            RegisterCommand<SelectGameCommand>();
            RegisterCommand<ListMaterialNodesCommand>();
            RegisterCommand<WriteTypescriptCommand>();
            RegisterCommand<BuildSbCommand>();
            RegisterCommand<BuildLightGridCommand>();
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
            m_Partitions[p_Mounter] = GamePartitions.ForGame(p_Mounter);
            return s_Id;
        }

        /// <summary>The mounted game of this key and its id. It is mounted if it is not one of those last used.</summary>
        internal (IEngineMounter Mounter, int Id) Kept(string p_Key, Func<IEngineMounter> p_Mount) => Kept(m_Kept, c_KeptGames, p_Key, p_Mount);

        /// <summary>The game of a mounter with the content of all its levels. It stays mounted. The mounter itself can have one level only.</summary>
        internal IEngineMounter WholeGame(IEngineMounter p_Game)
        {
            var s_Engine = p_Game.GetEngineType();
            var s_Path = p_Game.GetGamePath();
            var s_Name = p_Game.GetGame();
            return Kept($"{s_Path}\n{s_Engine}\n{s_Name}", () =>
            {
                var s_Whole = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
                if (s_Name != null)
                    s_Whole.SetGame(s_Name);
                s_Whole.Mount(s_Path, true, s_Engine).GetAwaiter().GetResult();
                return s_Whole;
            }).Mounter;
        }

        /// <summary><see cref="Kept(string, Func{IEngineMounter})"/> for the games that <c>build_object</c> mounts. The two do not push each other out.</summary>
        internal (IEngineMounter Mounter, int Id) KeptForObjects(string p_Key, Func<IEngineMounter> p_Mount) =>
            Kept(m_KeptObjectGames, c_KeptObjectGames, p_Key, p_Mount);

        private (IEngineMounter Mounter, int Id) Kept(List<(string Key, int Id)> p_Games, int p_Limit, string p_Key, Func<IEngineMounter> p_Mount)
        {
            p_Games.RemoveAll(p_Game => !m_Mounters.ContainsKey(p_Game.Id));

            int s_Id;
            if (p_Games.FindIndex(p_Game => p_Game.Key == p_Key) is >= 0 and var s_Index)
            {
                s_Id = p_Games[s_Index].Id;
                p_Games.RemoveAt(s_Index);
            }
            else
            {
                if (p_Games.Count == p_Limit)
                {
                    DeregisterMounter(p_Games[0].Id);
                    p_Games.RemoveAt(0);
                }

                s_Id = RegisterMounter(p_Mount());
            }

            p_Games.Add((p_Key, s_Id));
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
