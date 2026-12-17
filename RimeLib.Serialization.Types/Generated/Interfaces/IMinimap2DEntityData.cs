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

/// <summary>Minimap2DEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMinimap2DEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	uint AntialiasMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 CameraTransform { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	uint Fov { get; set; }
	/// <summary>In Venice.</summary>
	uint ImageHeight { get; set; }
	/// <summary>In Venice.</summary>
	uint ImageWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsPatch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Layer { get; set; }
	/// <summary>In Havana.</summary>
	float MapAlphaOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxActiveTiles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMinimap2DTextureAsset> Minimap2DTextureAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint OutputSize { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Tag { get; set; }
	/// <summary>In Venice.</summary>
	uint TerrainHeight { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Havana.</summary>
	bool UseViewWidthOverride { get; set; }
	/// <summary>In Havana.</summary>
	float ViewWidthOverride { get; set; }
	/// <summary>In Havana.</summary>
	int ViewWidthOverridePriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Visible { get; set; }
}
