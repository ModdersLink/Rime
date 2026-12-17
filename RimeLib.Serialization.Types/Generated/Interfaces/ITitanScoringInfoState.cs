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

/// <summary>TitanScoringInfoState, in Warsaw.</summary>
public interface ITitanScoringInfoState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float PulseInterval { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShipBarFillTexture { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShipBarOutlineTexture { get; set; }
}
