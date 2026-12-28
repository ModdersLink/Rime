using System.Collections.Generic;
using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2_0;

public sealed class ContainerTypeResolverFactory : IContainerTypeResolverFactory
{
    /// <summary>Battlefield 3's types, for when nobody says which game it is.</summary>
    public static GeneratedTypeResolver Default { get; } = new(typeof(Rime.Serialization.Venice.DataContainer).Assembly);

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IContainerTypeResolver Create(IReadOnlyList<Assembly> p_Bindings) =>
        p_Bindings.Count == 0 ? Default : new GeneratedTypeResolver(p_Bindings[0]);
}
