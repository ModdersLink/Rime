///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>MixerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMixerEntityData : IEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AccumulatedInputs { get; set; }
	bool ActivateOnCreation { get; set; }
	CtrRef<IMixerAsset> Mixer { get; set; }
}
