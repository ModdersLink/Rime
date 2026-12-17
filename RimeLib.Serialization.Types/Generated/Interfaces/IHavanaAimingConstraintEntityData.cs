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

/// <summary>HavanaAimingConstraintEntityData, in Havana.</summary>
public interface IHavanaAimingConstraintEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPitch { get; set; }
	/// <summary>In Havana.</summary>
	float MaxYaw { get; set; }
	/// <summary>In Havana.</summary>
	float MinPitch { get; set; }
	/// <summary>In Havana.</summary>
	float MinYaw { get; set; }
}
