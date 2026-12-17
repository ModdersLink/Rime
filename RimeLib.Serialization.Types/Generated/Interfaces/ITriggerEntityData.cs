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

/// <summary>TriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITriggerEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	float Delay { get; set; }
	bool Enabled { get; set; }
	bool RunOnce { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
}
