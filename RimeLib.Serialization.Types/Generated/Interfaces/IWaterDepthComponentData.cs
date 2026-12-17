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

/// <summary>WaterDepthComponentData, in Havana, Warsaw.</summary>
public interface IWaterDepthComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ResetOnStop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint UpdateRate { get; set; }
}
