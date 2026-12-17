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

/// <summary>InputThrottle, in Havana, Warsaw.</summary>
public interface IInputThrottle : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float BackwardSpeedSupressionAmount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardSpeedSupressionAmount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IgnoreBrakeSpeedThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SideSpeedSupressionAmount { get; set; }
}
