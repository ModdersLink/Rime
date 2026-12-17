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

/// <summary>EventSplitterEntityData, in Havana, Venice, Warsaw.</summary>
public interface IEventSplitterEntityData : IEntityData
{
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	Realm Realm { get; set; }
	bool RunOnce { get; set; }
}
