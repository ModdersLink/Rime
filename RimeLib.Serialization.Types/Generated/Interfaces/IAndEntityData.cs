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

/// <summary>AndEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAndEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	bool In1 { get; set; }
	/// <summary>In Venice.</summary>
	bool In2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint InputCount { get; set; }
	Realm Realm { get; set; }
}
