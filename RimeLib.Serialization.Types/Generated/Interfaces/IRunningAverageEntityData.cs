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

/// <summary>RunningAverageEntityData, in Havana, Warsaw.</summary>
public interface IRunningAverageEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint NumberOfValues { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
}
