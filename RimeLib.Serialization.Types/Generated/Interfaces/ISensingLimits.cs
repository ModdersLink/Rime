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

/// <summary>SensingLimits, in Venice.</summary>
public interface ISensingLimits : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float HearingCutoff { get; set; }
	/// <summary>In Venice.</summary>
	float HearingDistance { get; set; }
	/// <summary>In Venice.</summary>
	float PeripheralMovementCutoff { get; set; }
	/// <summary>In Venice.</summary>
	float PeripheralViewAngle { get; set; }
	/// <summary>In Venice.</summary>
	float PeripheralViewDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ViewAngle { get; set; }
	/// <summary>In Venice.</summary>
	float ViewDistance { get; set; }
}
