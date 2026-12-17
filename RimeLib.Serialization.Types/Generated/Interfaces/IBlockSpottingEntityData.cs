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

/// <summary>BlockSpottingEntityData, in Havana, Warsaw.</summary>
public interface IBlockSpottingEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlockingRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InitialDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LifeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UnspotControllables { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnspotTime { get; set; }
}
