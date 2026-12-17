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

/// <summary>AreaProximityEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAreaProximityEntityData : IEntityData
{
	bool AutoStart { get; set; }
	float ProximityDistance { get; set; }
	Realm Realm { get; set; }
	UpdatePass UpdatePass { get; set; }
}
