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

/// <summary>EmitterEntityData, in Havana, Venice, Warsaw.</summary>
public interface IEmitterEntityData : IEffectEntityData
{
	/// <summary>In Havana.</summary>
	byte DrawOrderSlot { get; set; }
	CtrRef<IEmitterAsset> Emitter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LocalPlayerOnly { get; set; }
}
