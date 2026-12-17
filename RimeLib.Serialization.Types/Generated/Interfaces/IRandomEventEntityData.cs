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

/// <summary>RandomEventEntityData, in Havana, Venice, Warsaw.</summary>
public interface IRandomEventEntityData : IEntityData
{
	bool AutoStart { get; set; }
	int Probability { get; set; }
	bool RandomizeFirstOnly { get; set; }
	Realm Realm { get; set; }
}
