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

/// <summary>FloatDecayEntityData, in Havana.</summary>
public interface IFloatDecayEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float ChangeRate { get; set; }
	/// <summary>In Havana.</summary>
	float DecayRate { get; set; }
	/// <summary>In Havana.</summary>
	float DecayValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float LowerBound { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	UpdatePass UpdatePass { get; set; }
	/// <summary>In Havana.</summary>
	float UpperBound { get; set; }
}
