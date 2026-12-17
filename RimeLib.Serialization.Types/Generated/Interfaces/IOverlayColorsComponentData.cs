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

/// <summary>OverlayColorsComponentData, in Havana.</summary>
public interface IOverlayColorsComponentData : IVisualEnvironmentComponentData
{
	/// <summary>In Havana.</summary>
	bool DrawCharacter { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawCharacterOccluded { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawFriendly { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawFriendlyOccluded { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawObject { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawObjectOccluded { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawWeapon { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawWeaponOccluded { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OverlayCharacterTexture { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OverlayFriendlyTexture { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OverlayObjectTexture { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> OverlayWeaponTexture { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ScannerCharacterColorTint { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ScannerFriendlyColorTint { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ScannerObjectColorTint { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 ScannerWeaponColorTint { get; set; }
}
