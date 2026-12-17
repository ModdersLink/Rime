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

/// <summary>AILocoBinding, in Havana, Venice, Warsaw.</summary>
public interface IAILocoBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef AIAction01 { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AIAction02 { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AIAction03 { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AIAction04 { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AITargetWorldAngle { get; set; }
	IAntRef AttentionState { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CruiseSpeedLevel { get; set; }
	IAntRef CurrentPoseEnum { get; set; }
	IAntRef EnableProceduralHeadAim { get; set; }
	IAntRef EndPoseEnum { get; set; }
	IAntRef EnterExitPoseEnum { get; set; }
	IAntRef LocoTarget { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef NavMeshForward { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef OnNavMesh { get; set; }
	IAntRef RunStyle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef StrafingEnabled { get; set; }
	IAntRef TargetSpeedLevel { get; set; }
	IAntRef TargetWaypointPosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef TargetWaypointRadius { get; set; }
}
