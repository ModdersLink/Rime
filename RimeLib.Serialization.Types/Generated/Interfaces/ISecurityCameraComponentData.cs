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

/// <summary>SecurityCameraComponentData, in Havana.</summary>
public interface ISecurityCameraComponentData : IBoneComponentData
{
	/// <summary>In Havana.</summary>
	bool Activated { get; set; }
	/// <summary>In Havana.</summary>
	float AlarmRange { get; set; }
	/// <summary>In Havana.</summary>
	float AutoRepairTime { get; set; }
	/// <summary>In Havana.</summary>
	float DetectionAngle { get; set; }
	/// <summary>In Havana.</summary>
	float DetectionRange { get; set; }
	/// <summary>In Havana.</summary>
	float SpottedTime { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Team { get; set; }
}
