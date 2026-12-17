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

/// <summary>CinematicInstanceRuntimeEntityData, in Havana.</summary>
public interface ICinematicInstanceRuntimeEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform FocusJoint { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Instance { get; set; }
	/// <summary>In Havana.</summary>
	uint InstanceHash { get; set; }
	/// <summary>In Havana.</summary>
	float ShotList { get; set; }
}
