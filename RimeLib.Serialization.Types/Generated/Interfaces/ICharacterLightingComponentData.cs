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

/// <summary>CharacterLightingComponentData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterLightingComponentData : IComponentData
{
	float BlendFactor { get; set; }
	Vec3 BottomLight { get; set; }
	float CameraUpRotation { get; set; }
	bool CharacterLightEnable { get; set; }
	CharacterLightingMode CharacterLightingMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndFadeDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float EndFadeOutDistance { get; set; }
	bool FirstPersonEnable { get; set; }
	bool LockToCameraDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartFadeDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartFadeOutDistance { get; set; }
	Vec3 TopLight { get; set; }
	float TopLightDirX { get; set; }
	float TopLightDirY { get; set; }
}
