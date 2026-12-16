using System.Collections.ObjectModel;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Utils;

namespace RimeLib.Editor.Sessions;

/// <summary>The open games. Opening reads a game's manifest off the calling thread; mounting is lazy.</summary>
public sealed class SessionManager
{
    private readonly object m_Lock = new();
    private readonly List<GameSession> m_Sessions = new();

    public IReadOnlyList<GameSession> Sessions
    {
        get
        {
            lock (m_Lock)
                return m_Sessions.ToArray();
        }
    }

    /// <summary>Raised after a session opens, on the thread that opened it.</summary>
    public event EventHandler<GameSession>? Opened;

    /// <summary>Raised after a session closes.</summary>
    public event EventHandler<GameSession>? Closed;

    /// <summary>
    /// Opens a game: loads its engine's support assemblies and bindings, and reads its manifest and
    /// superbundle list without mounting any. Cancelling stops waiting; a manifest read already
    /// underway finishes in the background and is thrown away.
    /// </summary>
    public async Task<GameSession> OpenAsync(GameSessionOptions p_Options, IProgress<SessionProgress>? p_Progress = null, CancellationToken p_Cancel = default)
    {
        if (!Directory.Exists(p_Options.GamePath))
            throw new DirectoryNotFoundException($"The game folder '{p_Options.GamePath}' does not exist.");

        p_Progress?.Report(new SessionProgress($"Loading {p_Options.Engine} support"));
        if (!AssemblyUtils.LoadEngine(p_Options.Engine))
            throw new NotSupportedException($"The {p_Options.Engine} engine is not supported, or its support files are missing.");

        var s_Bindings = new List<Assembly>();
        if (p_Options.Bindings != null)
        {
            if (!AssemblyUtils.TryLoadBindingAssembly(p_Options.Engine, p_Options.Bindings, out var s_Binding))
                throw new FileNotFoundException($"The bindings 'RimeLib.Bindings.{p_Options.Engine}.{p_Options.Bindings}' could not be loaded.");
            s_Bindings.Add(s_Binding);
        }

        var s_Types = EngineInterfaceRegistry.IsSupported<IContainerTypeResolverFactory>(p_Options.Engine)
            ? EngineInterfaceRegistry.Create<IContainerTypeResolverFactory>(p_Options.Engine).Create(s_Bindings)
            : throw new NotSupportedException($"No EBX type lookup is loaded for {p_Options.Engine}.");

        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Options.Engine);

        p_Progress?.Report(new SessionProgress("Reading the game's manifest"));
        await Task.Run(() => s_Mounter.Mount(p_Options.GamePath, false, p_Options.Engine), CancellationToken.None)
            .WaitAsync(p_Cancel).ConfigureAwait(false);

        var s_Session = new GameSession(p_Options, s_Mounter, s_Types);
        lock (m_Lock)
            m_Sessions.Add(s_Session);

        p_Progress?.Report(new SessionProgress("Opened", 1, 1));
        Opened?.Invoke(this, s_Session);
        return s_Session;
    }

    /// <summary>
    /// Closes a session: drops its parsed partitions and stops it accepting new mounts. Mounts already
    /// running finish in the background.
    /// </summary>
    public void Close(GameSession p_Session)
    {
        lock (m_Lock)
        {
            if (!m_Sessions.Remove(p_Session))
                return;
        }

        p_Session.Close();
        Closed?.Invoke(this, p_Session);
    }
}
