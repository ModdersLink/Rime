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

/// <summary>SpottingEntityData, in Venice, Warsaw.</summary>
public interface ISpottingEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId TeamToSpot { get; set; }
}
