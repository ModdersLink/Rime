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

/// <summary>CustomizeItemData, in Havana.</summary>
public interface ICustomizeItemData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float MaxAngleY { get; set; }
	/// <summary>In Havana.</summary>
	float MaxAngleZ { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCharacterAngleY { get; set; }
	/// <summary>In Havana.</summary>
	float MinAngleY { get; set; }
	/// <summary>In Havana.</summary>
	float MinCharacterAngleY { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 Offset { get; set; }
	/// <summary>In Havana.</summary>
	float RotAroundCameraY { get; set; }
	/// <summary>In Havana.</summary>
	float StartRotY { get; set; }
	/// <summary>In Havana.</summary>
	float StartRotZ { get; set; }
}
