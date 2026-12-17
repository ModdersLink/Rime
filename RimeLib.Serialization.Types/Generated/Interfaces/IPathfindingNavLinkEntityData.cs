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

/// <summary>PathfindingNavLinkEntityData, in Havana.</summary>
public interface IPathfindingNavLinkEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AltPlayAnimationData { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform AnimTrajectoryFinalFrame { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform ConnectJointTransform { get; set; }
	/// <summary>In Havana.</summary>
	List<LinearTransform> ConnectTransforms { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableOnInit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxSimultaneous { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NavLinkData { get; set; }
	/// <summary>In Havana.</summary>
	PathfindingNavLinkDirection NavLinkDirection { get; set; }
	/// <summary>In Havana.</summary>
	List<int> NavLinkLayers { get; set; }
	/// <summary>In Havana.</summary>
	PathfindingNavLinkPenalty NavLinkPenalty { get; set; }
	/// <summary>In Havana.</summary>
	uint NavLinkUsageFlags { get; set; }
	/// <summary>In Havana.</summary>
	List<Vec3> Points { get; set; }
	/// <summary>In Havana.</summary>
	float WaitForContinueTime { get; set; }
}
