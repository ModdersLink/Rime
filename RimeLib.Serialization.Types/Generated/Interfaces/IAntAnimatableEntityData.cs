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

/// <summary>AntAnimatableEntityData, in Havana, Warsaw.</summary>
public interface IAntAnimatableEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntAnimationHandlerData AnimationData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoActivate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableAutoDistanceCulling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AnimationControlModeEnum InitialAnimationControlMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InitialForceDisableCulling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Interpolation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	JointOutputModeEnum JointOutputMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> JointOutputPropertyIds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SubRealm SubRealm { get; set; }
}
