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

/// <summary>AILocoBaseTaskData, in Havana, Venice, Warsaw.</summary>
public interface IAILocoBaseTaskData : IEbxSerializable
{
	AntAttentionStateEnum AttentionChangeMovingTowards { get; set; }
	AntAttentionStateEnum AttentionStateChange { get; set; }
	/// <summary>In Havana.</summary>
	List<LinearTransform> ConnectTransforms { get; set; }
	bool IsScripted { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> PlayAnimation { get; set; }
	AntPoseEnum PoseChange { get; set; }
	AntPoseEnum PoseChangeMovingTowards { get; set; }
	float Radius { get; set; }
	AntSpeedLevel SpeedChangeMovingTowards { get; set; }
	AntSpeedLevel SpeedLevelChange { get; set; }
}
