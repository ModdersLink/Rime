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

/// <summary>BoolHubEntityData, in Havana, Venice, Warsaw.</summary>
public interface IBoolHubEntityData : IEntityData
{
	/// <summary>In Havana, Venice.</summary>
	int InputCount { get; set; }
	int InputSelect { get; set; }
	Realm Realm { get; set; }
}
