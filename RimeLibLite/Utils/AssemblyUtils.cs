using System;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Utils
{
    public static class AssemblyUtils
    {
        /// <summary>
        /// The support assemblies a mounted game may use, besides Content. Not every engine has
        /// every one, so each is optional.
        /// </summary>
        private static readonly AssemblyType[] s_OptionalEngineAssemblies =
        [
            AssemblyType.Havok,
            AssemblyType.Texture,
            AssemblyType.Serialization,
            AssemblyType.Shader,
            AssemblyType.Mesh,
            AssemblyType.Terrain,
            AssemblyType.Toolkit,
        ];

        /// <summary>
        /// Loads everything needed to mount a game of an engine: its Content assembly, which is
        /// required, then whichever of the other support assemblies the engine has.
        /// </summary>
        /// <returns>false when no Content assembly with support for the engine could be loaded (the engine is
        /// unsupported or its files are missing).</returns>
        public static bool LoadEngine(EngineType p_Engine)
        {
            if (!LoadSupportAssembly(AssemblyType.Content, p_Engine))
                return false;

            foreach (var s_AssemblyType in s_OptionalEngineAssemblies)
                LoadSupportAssembly(s_AssemblyType, p_Engine);

            return true;
        }

        /// <summary>
        /// Loads the assemblies with an engine's support of one kind. An assembly is named after the oldest
        /// engine it supports and its types name the later ones, so those of older engines are loaded too, and
        /// <see cref="EngineInterfaceRegistry"/> picks the newest implementation that supports the engine.
        /// </summary>
        /// <returns>Whether any was loaded; for Content, which decides whether a game can be mounted at all, whether
        /// one supports the engine.</returns>
        public static bool LoadSupportAssembly(AssemblyType p_AssemblyType, EngineType p_Engine)
        {
            var s_BaseAssembly = "RimeLib." + p_AssemblyType;

            if (!LoadAssembly(s_BaseAssembly))
                return false;

            var s_Loaded = false;
            foreach (var s_Engine in Enum.GetValues<EngineType>())
            {
                if (s_Engine <= p_Engine)
                    s_Loaded |= LoadAssembly($"{s_BaseAssembly}.{s_Engine}");
            }

            return s_Loaded && (p_AssemblyType != AssemblyType.Content || EngineInterfaceRegistry.CreateAll<IEngineInterface>(p_Engine)
                .Any(p_I => p_I.GetType().Assembly.GetName().Name!.StartsWith(s_BaseAssembly + ".", StringComparison.Ordinal)));
        }
        
        public static bool LoadBindingAssembly(string p_GameName)
        {
            var s_BindingsAssembly = $"RimeLib.Serialization.{p_GameName}";
            return LoadAssembly(s_BindingsAssembly);
        }

        /// <summary>
        /// Loads the assembly with a game's types (<c>RimeLib.Serialization.{game}</c>) and returns it, so
        /// a game session can build its own type lookup from it.
        /// </summary>
        public static bool TryLoadBindingAssembly(string p_GameName, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Assembly? p_Assembly)
        {
            var s_Name = $"RimeLib.Serialization.{p_GameName}";
            p_Assembly = null;

            if (!LoadAssembly(s_Name))
                return false;

            foreach (var s_Assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (s_Assembly.GetName().Name == s_Name)
                {
                    p_Assembly = s_Assembly;
                    return true;
                }
            }

            return false;
        }

        public static string? GetAssemblyPath(string p_Name)
        {
            var s_DllName = p_Name + ".dll";

            // If this exists in our working directory then return that path.
            if (File.Exists(s_DllName))
                return Path.GetFullPath(s_DllName);

            // Otherwise, look in all system PATH folders.
            var s_Path = Environment.GetEnvironmentVariable("PATH");

            if (string.IsNullOrWhiteSpace(s_Path))
                return null;

            var s_PathFolders = s_Path.Split(Path.PathSeparator);

            foreach (var s_Folder in s_PathFolders)
            {
                var s_AssemblyPath = Path.Combine(s_Folder, s_DllName);

                if (File.Exists(s_AssemblyPath))
                    return s_AssemblyPath;
            }

            return null;
        }

        private static bool LoadAssembly(string p_Name)
        {
            try
            {
                // Try using just its assembly name first.
                Assembly.Load(p_Name);
                return true;
            }
            catch
            {
                // If that fails, try loading the file. LoadFrom (not LoadFile) loads into the default
                // context and resolves the assembly's own dependencies from its folder, so e.g.
                // Content.X can find Serialization.X even when neither is in the app's deps.json.
                try
                {
                    var s_Path = GetAssemblyPath(p_Name);
                    if (s_Path is null)
                        return false;

                    Assembly.LoadFrom(s_Path);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
