using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Frostbite;

namespace RimeLib.Animation.Frostbite
{
    /// <summary>
    /// An AnimationSet bank as its source engine decoded it, for another engine's writer. The objects keep their bank
    /// order, which the indices of an AntAnimationSetAsset count, and refer to each other by local id.
    /// </summary>
    public sealed record ImportedAnimationBank(IReadOnlyList<ImportedBankObject> Objects);

    public abstract record ImportedBankObject;

    /// <summary>An object as the source stored it, in the source's layout. A writer copies it into its own layout of the same name.</summary>
    public sealed record SourceObject(Instance Object) : ImportedBankObject;

    /// <summary>A controller the source interprets, with its local id and name.</summary>
    public abstract record BankController(Guid Id, string? Name) : ImportedBankObject;

    /// <summary>
    /// A controller that plays the clip Anim on Target. TickOffset and TrimOffset are zero for a clip played from its
    /// first tick.
    /// </summary>
    public sealed record ClipController(Guid Id, string? Name, Guid Target, Guid Anim, float Ticks, float Fps, float FpsScale,
        byte DeltaTrajectory, float Distance, float TickOffset, float TrimOffset) : BankController(Id, Name);

    /// <summary>A controller that loops the whole of the clip controller Subject from its first tick, ending at LoopEnd.</summary>
    public sealed record LoopingController(Guid Id, string? Name, Guid Subject, float LoopEnd) : BankController(Id, Name);

    /// <summary>The update of the bank's root controller.</summary>
    public sealed record ControllerUpdate(Guid Id, string? Name) : BankController(Id, Name);

    /// <summary>The feature that runs Controller with InitParams.</summary>
    public sealed record ControllerFeature(Guid Id, string? Name, Guid Controller, Guid InitParams) : BankController(Id, Name);

    /// <summary>Reads this engine's AnimationSet banks for another engine's <see cref="IImportedAnimationBankWriter"/>.</summary>
    public interface IAnimationBankImporter : IEngineInterface
    {
        ImportedAnimationBank Import(byte[] p_Bank);
    }

    /// <summary>Writes an AnimationSet bank another engine imported as this engine's bank.</summary>
    public interface IImportedAnimationBankWriter : IEngineInterface
    {
        /// <summary>The bank. What this engine cannot store is left out and written to <paramref name="p_Log"/>.</summary>
        byte[] Write(ImportedAnimationBank p_Bank, TextWriter p_Log);
    }
}
