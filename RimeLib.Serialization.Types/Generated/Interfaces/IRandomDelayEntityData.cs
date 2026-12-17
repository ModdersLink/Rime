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

/// <summary>RandomDelayEntityData, in Havana, Venice, Warsaw.</summary>
public interface IRandomDelayEntityData : IEntityData
{
	bool AutoStart { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	float MaxDelay { get; set; }
	float MinDelay { get; set; }
	Realm Realm { get; set; }
	bool RunOnce { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrueRandom { get; set; }
}
