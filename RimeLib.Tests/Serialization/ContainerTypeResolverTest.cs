using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using Xunit;
using Registry2013 = RimeLib.Serialization.Frostbite2013_2.DataContainerTypeRegistry;
using Resolver2_0 = RimeLib.Serialization.Frostbite2_0.ContainerTypeResolver;

namespace RimeLib.Tests.Serialization;

public class ContainerTypeResolverTest
{
    /// <summary>
    /// An in-memory binding assembly defining <c>fb.<paramref name="p_TypeName"/></c> as a container
    /// type with one field, so two bindings can define the same name differently.
    /// </summary>
    private static Assembly Binding(string p_Game, string p_TypeName, string p_Field)
    {
        var s_Assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName($"RimeLib.Bindings.Frostbite2013_2.{p_Game}"), AssemblyBuilderAccess.Run);
        var s_Type = s_Assembly.DefineDynamicModule(p_Game).DefineType($"fb.{p_TypeName}", TypeAttributes.Public | TypeAttributes.Class);
        s_Type.SetCustomAttribute(new CustomAttributeBuilder(typeof(ContainerTypeAttribute).GetConstructor([typeof(byte), typeof(ushort)])!, [(byte)4, (ushort)4]));
        s_Type.DefineField(p_Field, typeof(int), FieldAttributes.Public);
        s_Type.CreateType();
        return s_Assembly;
    }

    [Fact]
    public void TwoGamesOnOneEngine_ResolveTheirOwnBindings()
    {
        var s_GameA = new Registry2013([Binding("GameA", "RimeTestOnlyType", "FieldOfA")]);
        var s_GameB = new Registry2013([Binding("GameB", "RimeTestOnlyType", "FieldOfB")]);

        var s_TypeA = s_GameA.FindType("RimeTestOnlyType");
        var s_TypeB = s_GameB.FindType("RimeTestOnlyType");

        Assert.NotNull(s_TypeA);
        Assert.NotNull(s_TypeB);
        Assert.NotSame(s_TypeA, s_TypeB);
        Assert.NotNull(s_TypeA!.GetField("FieldOfA"));
        Assert.NotNull(s_TypeB!.GetField("FieldOfB"));
    }

    [Fact]
    public void AGameDoesNotSeeAnotherGamesBindings()
    {
        var s_WithBinding = new Registry2013([Binding("GameC", "RimeTestOnlyTypeC", "Field")]);
        var s_Without = new Registry2013([]);

        Assert.NotNull(s_WithBinding.FindType("RimeTestOnlyTypeC"));
        Assert.Null(s_Without.FindType("RimeTestOnlyTypeC"));
        Assert.Throws<ArgumentException>(() => ((IContainerTypeResolver)s_Without).GetType("RimeTestOnlyTypeC"));
    }

    [Fact]
    public void EngineTypes_WinOverBindings_AndDontLeakAcrossEngines()
    {
        // A type every engine assembly defines: the 2013.2 registry gives its own, the 2.0 resolver its own.
        var s_Name = typeof(Registry2013).Assembly.GetTypes()
            .Where(p_Type => p_Type.GetCustomAttribute<ContainerTypeAttribute>() != null)
            .Select(p_Type => p_Type.Name)
            .First(p_Name => Resolver2_0.Instance.FindType(p_Name) != null);

        var s_Registry = new Registry2013([Binding("GameD", s_Name, "Shadow")]);

        Assert.Same(typeof(Registry2013).Assembly, s_Registry.FindType(s_Name)!.Assembly);
        Assert.Same(typeof(Resolver2_0).Assembly, Resolver2_0.Instance.FindType(s_Name)!.Assembly);
    }
}
