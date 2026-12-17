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

/// <summary>VehicleHudData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleHudData : IEbxSerializable
{
	CtrRef<IVehicleCustomizationAsset> Customization { get; set; }
	Vec3 CustomizationOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	bool IsImportant { get; set; }
	UIHudIcon MinimapIcon { get; set; }
	/// <summary>In Havana.</summary>
	bool OnlyDrawWhenSpotted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RotateInMap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowHealth { get; set; }
	CtrRef<ITextureAsset> Texture { get; set; }
	uint VehicleItemHash { get; set; }
}
