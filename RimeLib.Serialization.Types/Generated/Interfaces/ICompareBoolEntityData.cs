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

/// <summary>CompareBoolEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICompareBoolEntityData : IEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysSend { get; set; }
	bool Bool { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	Realm Realm { get; set; }
	bool TriggerOnPropertyChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TriggerOnStart { get; set; }
}
