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

/// <summary>EventGateEntityData, in Havana, Venice, Warsaw.</summary>
public interface IEventGateEntityData : IEntityData
{
	bool Default { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	Realm Realm { get; set; }
}
