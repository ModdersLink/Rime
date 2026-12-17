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

/// <summary>InspectViewPointData, in Venice, Warsaw.</summary>
public interface IInspectViewPointData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float AdjustmentYaw { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IInspectAnimationTriggerData> AnimationTriggers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<IAntRef> ContinuousAnimationSignal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Distance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Fixed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FovOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float LookAtHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Pitch { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ViewPointID { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Yaw { get; set; }
}
