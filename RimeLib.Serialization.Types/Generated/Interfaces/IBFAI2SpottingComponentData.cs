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

/// <summary>BFAI2SpottingComponentData, in Havana, Warsaw.</summary>
public interface IBFAI2SpottingComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float SpottingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpottingFov { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VisorEquipHoldTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int VisorWeaponIndex { get; set; }
}
