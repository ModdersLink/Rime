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

/// <summary>StopWatchEntityData, in Havana, Venice, Warsaw.</summary>
public interface IStopWatchEntityData : IEntityData
{
	float Multiplier { get; set; }
	Realm Realm { get; set; }
	float TriggerOnTime { get; set; }
	UpdatePass UpdatePass { get; set; }
}
