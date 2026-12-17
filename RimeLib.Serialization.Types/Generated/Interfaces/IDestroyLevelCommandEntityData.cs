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

/// <summary>DestroyLevelCommandEntityData, in Venice.</summary>
public interface IDestroyLevelCommandEntityData : IGameEntityData
{
	/// <summary>In Venice.</summary>
	uint DestroyDelay { get; set; }
	/// <summary>In Venice.</summary>
	uint InstanceCountDestroyedPerFrame { get; set; }
}
